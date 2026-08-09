namespace SaccoCore.Domain.Guarantors;

/// <summary>
/// Computes a member's available guaranteeing capacity:
/// AvailableGuaranteeCapacity = (Shares x GuarantorMultiplier) - SUM(ActiveGuaranteedAmounts).
/// Pure and stateless: the caller (Application layer) supplies the member's current share
/// balance and the set of guarantee commitments to consider - this service does no I/O itself.
/// </summary>
public static class GuarantorCapacityCalculator
{
    public static GuarantorLiability Calculate(
        Guid memberId,
        decimal shareBalance,
        decimal guarantorMultiplier,
        IEnumerable<Guarantor> activeGuarantees,
        DateTime asOfUtc)
    {
        ArgumentNullException.ThrowIfNull(activeGuarantees);

        var totalCapacity = shareBalance * guarantorMultiplier;
        var committed = activeGuarantees
            .Where(g => g.MemberId == memberId && g.Status == GuarantorStatus.Active)
            .Sum(g => g.GuaranteedAmount);

        return GuarantorLiability.Snapshot(memberId, totalCapacity, committed, asOfUtc);
    }

    public static bool HasSufficientCapacity(GuarantorLiability liability, decimal requestedGuaranteeAmount)
    {
        ArgumentNullException.ThrowIfNull(liability);
        return liability.AvailableGuaranteeCapacity >= requestedGuaranteeAmount;
    }
}
