using SaccoCore.Domain.Common;
using SaccoCore.Domain.Exceptions;

namespace SaccoCore.Domain.Products;

public class LoanProduct : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; }
    public string Code { get; private set; }
    public decimal SharesMultiplier { get; private set; }
    public decimal GuarantorMultiplier { get; private set; }
    public decimal InterestRate { get; private set; }
    public InterestCalculationMethod InterestMethod { get; private set; }
    public int MaxTermMonths { get; private set; }
    public int MinGuarantors { get; private set; }
    public decimal PenaltyRate { get; private set; }
    public bool IsActive { get; private set; }

    private LoanProduct()
    {
        Name = null!;
        Code = null!;
    }

    private LoanProduct(
        string name,
        string code,
        decimal sharesMultiplier,
        decimal guarantorMultiplier,
        decimal interestRate,
        InterestCalculationMethod interestMethod,
        int maxTermMonths,
        int minGuarantors,
        decimal penaltyRate)
    {
        Name = name;
        Code = code;
        SharesMultiplier = sharesMultiplier;
        GuarantorMultiplier = guarantorMultiplier;
        InterestRate = interestRate;
        InterestMethod = interestMethod;
        MaxTermMonths = maxTermMonths;
        MinGuarantors = minGuarantors;
        PenaltyRate = penaltyRate;
        IsActive = true;
    }

    public static LoanProduct Create(
        string name,
        string code,
        decimal sharesMultiplier,
        decimal guarantorMultiplier,
        decimal interestRate,
        InterestCalculationMethod interestMethod,
        int maxTermMonths,
        int minGuarantors,
        decimal penaltyRate)
    {
        Guard.AgainstNullOrWhiteSpace(name, nameof(name));
        Guard.AgainstNullOrWhiteSpace(code, nameof(code));
        Guard.AgainstNegativeOrZero(sharesMultiplier, nameof(sharesMultiplier));
        Guard.AgainstNegative(guarantorMultiplier, nameof(guarantorMultiplier));
        Guard.AgainstNegative(interestRate, nameof(interestRate));
        Guard.AgainstNegative(penaltyRate, nameof(penaltyRate));

        if (maxTermMonths <= 0)
        {
            throw new DomainException("Maximum term must be greater than zero months.");
        }

        if (minGuarantors < 0)
        {
            throw new DomainException("Minimum guarantors cannot be negative.");
        }

        return new LoanProduct(
            name.Trim(),
            code.Trim().ToUpperInvariant(),
            sharesMultiplier,
            guarantorMultiplier,
            interestRate,
            interestMethod,
            maxTermMonths,
            minGuarantors,
            penaltyRate);
    }

    public void UpdateRates(decimal interestRate, decimal penaltyRate)
    {
        Guard.AgainstNegative(interestRate, nameof(interestRate));
        Guard.AgainstNegative(penaltyRate, nameof(penaltyRate));

        InterestRate = interestRate;
        PenaltyRate = penaltyRate;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
