using SaccoCore.Domain.Common;
using SaccoCore.Domain.Payments;

namespace SaccoCore.Domain.Savings;

public enum SavingsTransactionType
{
    Deposit,
    Withdrawal,
    InterestAccrual,
}

public class SavingsTransaction : BaseEntity
{
    public Guid SavingsAccountId { get; private set; }
    public SavingsAccount? SavingsAccount { get; private set; }
    public SavingsTransactionType Type { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime TransactionDateUtc { get; private set; }
    public PaymentChannel Channel { get; private set; }
    public string? Reference { get; private set; }

    private SavingsTransaction()
    {
    }

    private SavingsTransaction(Guid savingsAccountId, SavingsTransactionType type, decimal amount, PaymentChannel channel, DateTime transactionDateUtc, string? reference)
    {
        SavingsAccountId = savingsAccountId;
        Type = type;
        Amount = amount;
        Channel = channel;
        TransactionDateUtc = transactionDateUtc;
        Reference = reference;
    }

    // Only SavingsAccount may create a SavingsTransaction: it is a child entity of that aggregate.
    internal static SavingsTransaction Create(Guid savingsAccountId, SavingsTransactionType type, decimal amount, PaymentChannel channel, DateTime transactionDateUtc, string? reference)
        => new(savingsAccountId, type, amount, channel, transactionDateUtc, reference);
}
