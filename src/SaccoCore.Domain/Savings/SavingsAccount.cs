using SaccoCore.Domain.Common;
using SaccoCore.Domain.Exceptions;
using SaccoCore.Domain.Members;
using SaccoCore.Domain.Payments;
using SaccoCore.Domain.Products;

namespace SaccoCore.Domain.Savings;

public enum SavingsAccountStatus
{
    Active,
    Dormant,
    Closed,
}

public class SavingsAccount : AuditableEntity, IAggregateRoot
{
    private readonly List<SavingsTransaction> _transactions = [];

    public string AccountNumber { get; private set; }
    public Guid MemberId { get; private set; }
    public Member? Member { get; private set; }
    public Guid SavingsProductId { get; private set; }
    public SavingsProduct? SavingsProduct { get; private set; }
    public decimal Balance { get; private set; }
    public SavingsAccountStatus Status { get; private set; }

    public IReadOnlyCollection<SavingsTransaction> Transactions => _transactions.AsReadOnly();

    private SavingsAccount()
    {
        AccountNumber = null!;
    }

    private SavingsAccount(string accountNumber, Guid memberId, Guid savingsProductId)
    {
        AccountNumber = accountNumber;
        MemberId = memberId;
        SavingsProductId = savingsProductId;
        Balance = 0m;
        Status = SavingsAccountStatus.Active;
    }

    public static SavingsAccount Open(string accountNumber, Guid memberId, SavingsProduct product)
    {
        Guard.AgainstNullOrWhiteSpace(accountNumber, nameof(accountNumber));
        ArgumentNullException.ThrowIfNull(product);

        if (!product.IsActive)
        {
            throw new DomainException($"Savings product '{product.Name}' is not active.");
        }

        if (product.Type != SavingsProductType.Standard)
        {
            throw new DomainException("Only standard savings products can be opened as a standard savings account.");
        }

        return new SavingsAccount(accountNumber.Trim(), memberId, product.Id);
    }

    public SavingsTransaction Deposit(decimal amount, PaymentChannel channel, DateTime transactionDateUtc, string? reference = null)
    {
        Guard.AgainstNegativeOrZero(amount, nameof(amount));

        if (Status == SavingsAccountStatus.Closed)
        {
            throw new DomainException("Cannot deposit into a closed savings account.");
        }

        var transaction = SavingsTransaction.Create(Id, SavingsTransactionType.Deposit, amount, channel, transactionDateUtc, reference);
        _transactions.Add(transaction);
        Balance += amount;

        if (Status == SavingsAccountStatus.Dormant)
        {
            Status = SavingsAccountStatus.Active;
        }

        return transaction;
    }

    /// <summary>
    /// The minimum-balance floor is owned by the SavingsProduct (a separate aggregate), so the
    /// caller supplies it explicitly rather than this account reaching into a navigation property
    /// that may not be loaded.
    /// </summary>
    public SavingsTransaction Withdraw(decimal amount, decimal minimumBalance, PaymentChannel channel, DateTime transactionDateUtc, string? reference = null)
    {
        Guard.AgainstNegativeOrZero(amount, nameof(amount));

        if (Status != SavingsAccountStatus.Active)
        {
            throw new DomainException($"Cannot withdraw from a savings account in {Status} status.");
        }

        if (Balance - amount < minimumBalance)
        {
            throw new DomainException($"Withdrawal would breach the minimum balance requirement of {minimumBalance:N2}.");
        }

        var transaction = SavingsTransaction.Create(Id, SavingsTransactionType.Withdrawal, amount, channel, transactionDateUtc, reference);
        _transactions.Add(transaction);
        Balance -= amount;

        return transaction;
    }

    public SavingsTransaction AccrueInterest(decimal amount, DateTime transactionDateUtc)
    {
        Guard.AgainstNegativeOrZero(amount, nameof(amount));

        if (Status != SavingsAccountStatus.Active)
        {
            throw new DomainException($"Cannot accrue interest on a savings account in {Status} status.");
        }

        var transaction = SavingsTransaction.Create(Id, SavingsTransactionType.InterestAccrual, amount, PaymentChannel.InternalTransfer, transactionDateUtc, "Interest accrual");
        _transactions.Add(transaction);
        Balance += amount;

        return transaction;
    }

    public void MarkDormant()
    {
        if (Status != SavingsAccountStatus.Active)
        {
            throw new DomainException($"Cannot mark a savings account dormant from {Status} status.");
        }

        Status = SavingsAccountStatus.Dormant;
    }

    public void Close()
    {
        if (Status == SavingsAccountStatus.Closed)
        {
            throw new DomainException("Savings account is already closed.");
        }

        if (Balance != 0)
        {
            throw new DomainException("Cannot close a savings account with a non-zero balance.");
        }

        Status = SavingsAccountStatus.Closed;
    }
}
