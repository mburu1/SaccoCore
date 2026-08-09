using SaccoCore.Domain.Common;
using SaccoCore.Domain.Exceptions;
using SaccoCore.Domain.Members;
using SaccoCore.Domain.Products;

namespace SaccoCore.Domain.Savings;

public class FixedDepositAccount : AuditableEntity, IAggregateRoot
{
    public string AccountNumber { get; private set; }
    public Guid MemberId { get; private set; }
    public Member? Member { get; private set; }
    public Guid SavingsProductId { get; private set; }
    public SavingsProduct? SavingsProduct { get; private set; }
    public decimal PrincipalAmount { get; private set; }
    public decimal InterestRate { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly MaturityDate { get; private set; }
    public bool IsMatured { get; private set; }

    private FixedDepositAccount()
    {
        AccountNumber = null!;
    }

    private FixedDepositAccount(
        string accountNumber,
        Guid memberId,
        Guid savingsProductId,
        decimal principalAmount,
        decimal interestRate,
        DateOnly startDate,
        DateOnly maturityDate)
    {
        AccountNumber = accountNumber;
        MemberId = memberId;
        SavingsProductId = savingsProductId;
        PrincipalAmount = principalAmount;
        InterestRate = interestRate;
        StartDate = startDate;
        MaturityDate = maturityDate;
    }

    public static FixedDepositAccount Open(string accountNumber, Guid memberId, SavingsProduct product, decimal principalAmount, DateOnly startDate)
    {
        Guard.AgainstNullOrWhiteSpace(accountNumber, nameof(accountNumber));
        ArgumentNullException.ThrowIfNull(product);
        Guard.AgainstNegativeOrZero(principalAmount, nameof(principalAmount));

        if (!product.IsActive)
        {
            throw new DomainException($"Savings product '{product.Name}' is not active.");
        }

        if (product.Type != SavingsProductType.FixedDeposit || product.LockInPeriodMonths is null)
        {
            throw new DomainException("Only fixed deposit products can be opened as a fixed deposit account.");
        }

        if (principalAmount < product.MinimumBalance)
        {
            throw new DomainException($"Principal amount must be at least {product.MinimumBalance:N2}.");
        }

        var maturityDate = startDate.AddMonths(product.LockInPeriodMonths.Value);
        return new FixedDepositAccount(accountNumber.Trim(), memberId, product.Id, principalAmount, product.InterestRate, startDate, maturityDate);
    }

    public decimal CalculateMaturityValue()
    {
        var termMonths = (MaturityDate.Year - StartDate.Year) * 12 + MaturityDate.Month - StartDate.Month;
        var interest = PrincipalAmount * (InterestRate / 100m) * termMonths / 12m;
        return PrincipalAmount + interest;
    }

    public void MarkMatured(DateOnly asOfDate)
    {
        if (IsMatured)
        {
            throw new DomainException("Fixed deposit account has already matured.");
        }

        if (asOfDate < MaturityDate)
        {
            throw new DomainException($"Fixed deposit does not mature until {MaturityDate:yyyy-MM-dd}.");
        }

        IsMatured = true;
    }
}
