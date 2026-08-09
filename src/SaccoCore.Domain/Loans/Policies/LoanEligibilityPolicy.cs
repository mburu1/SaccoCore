namespace SaccoCore.Domain.Loans.Policies;

public sealed record LoanEligibilityContext(
    decimal RequestedPrincipal,
    decimal MemberShareBalance,
    decimal ProductSharesMultiplier,
    decimal ProductGuarantorMultiplier,
    int ProductMinGuarantors,
    decimal MemberExistingActiveLoanExposure,
    IReadOnlyCollection<decimal> GuarantorAvailableCapacities);

public enum LoanEligibilityFailureReason
{
    None,
    ExceedsShareBasedCeiling,
    InsufficientGuarantorCount,
    InsufficientGuarantorCapacity,
    ExceedsMemberExposureLimit,
}

public sealed record LoanEligibilityResult(bool IsEligible, LoanEligibilityFailureReason FailureReason, string? Detail)
{
    public static LoanEligibilityResult Eligible() => new(true, LoanEligibilityFailureReason.None, null);

    public static LoanEligibilityResult NotEligible(LoanEligibilityFailureReason reason, string detail) => new(false, reason, detail);
}

/// <summary>
/// Evaluates whether a proposed loan meets its product's eligibility rules, in a fixed order
/// of precedence: shares-based ceiling, guarantor count, guarantor capacity, exposure ceiling.
/// Pure and stateless: the caller (Application layer) is responsible for loading the member's
/// share balance, existing exposure, and each guarantor's available capacity before calling this.
/// </summary>
public static class LoanEligibilityPolicy
{
    public static LoanEligibilityResult Evaluate(LoanEligibilityContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var shareBasedCeiling = context.MemberShareBalance * context.ProductSharesMultiplier;
        if (context.RequestedPrincipal > shareBasedCeiling)
        {
            return LoanEligibilityResult.NotEligible(
                LoanEligibilityFailureReason.ExceedsShareBasedCeiling,
                $"Requested principal of {context.RequestedPrincipal:N2} exceeds the share-based ceiling of {shareBasedCeiling:N2}.");
        }

        if (context.GuarantorAvailableCapacities.Count < context.ProductMinGuarantors)
        {
            return LoanEligibilityResult.NotEligible(
                LoanEligibilityFailureReason.InsufficientGuarantorCount,
                $"At least {context.ProductMinGuarantors} guarantor(s) are required; {context.GuarantorAvailableCapacities.Count} were provided.");
        }

        var requiredGuaranteeCover = context.RequestedPrincipal * context.ProductGuarantorMultiplier;
        var totalAvailableCapacity = context.GuarantorAvailableCapacities.Sum();
        if (totalAvailableCapacity < requiredGuaranteeCover)
        {
            return LoanEligibilityResult.NotEligible(
                LoanEligibilityFailureReason.InsufficientGuarantorCapacity,
                $"Guarantors offer {totalAvailableCapacity:N2} in available capacity but {requiredGuaranteeCover:N2} is required.");
        }

        var projectedExposure = context.MemberExistingActiveLoanExposure + context.RequestedPrincipal;
        if (projectedExposure > shareBasedCeiling)
        {
            return LoanEligibilityResult.NotEligible(
                LoanEligibilityFailureReason.ExceedsMemberExposureLimit,
                $"Combined exposure of {projectedExposure:N2} (existing {context.MemberExistingActiveLoanExposure:N2} + requested {context.RequestedPrincipal:N2}) would exceed the share-based ceiling of {shareBasedCeiling:N2}.");
        }

        return LoanEligibilityResult.Eligible();
    }
}
