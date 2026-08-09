using SaccoCore.Domain.Common;
using SaccoCore.Domain.Exceptions;

namespace SaccoCore.Domain.Products;

public enum SavingsProductType
{
    Standard,
    FixedDeposit
}

public class SavingsProduct : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; }
    public string Code { get; private set; }
    public SavingsProductType Type { get; private set; }
    public decimal InterestRate { get; private set; }
    public decimal MinimumBalance { get; private set; }
    public int? LockInPeriodMonths { get; private set; }
    public bool IsActive { get; private set; }

    private SavingsProduct()
    {
        Name = null!;
        Code = null!;
    }

    private SavingsProduct(string name, string code, SavingsProductType type, decimal interestRate, decimal minimumBalance, int? lockInPeriodMonths)
    {
        Name = name;
        Code = code;
        Type = type;
        InterestRate = interestRate;
        MinimumBalance = minimumBalance;
        LockInPeriodMonths = lockInPeriodMonths;
        IsActive = true;
    }

    public static SavingsProduct Create(string name, string code, SavingsProductType type, decimal interestRate, decimal minimumBalance, int? lockInPeriodMonths)
    {
        Guard.AgainstNullOrWhiteSpace(name, nameof(name));
        Guard.AgainstNullOrWhiteSpace(code, nameof(code));
        Guard.AgainstNegative(interestRate, nameof(interestRate));
        Guard.AgainstNegative(minimumBalance, nameof(minimumBalance));

        if (type == SavingsProductType.FixedDeposit && (lockInPeriodMonths is null || lockInPeriodMonths <= 0))
        {
            throw new DomainException("Fixed deposit products must define a positive lock-in period.");
        }

        return new SavingsProduct(name.Trim(), code.Trim().ToUpperInvariant(), type, interestRate, minimumBalance, lockInPeriodMonths);
    }

    public void UpdateInterestRate(decimal interestRate)
    {
        Guard.AgainstNegative(interestRate, nameof(interestRate));
        InterestRate = interestRate;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
