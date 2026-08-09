using SaccoCore.Domain.Common;

namespace SaccoCore.Domain.Shares;

public enum ShareTransactionType
{
    Purchase,
    Withdrawal,
    Transfer
}

public class ShareTransaction : BaseEntity
{
    public Guid ShareAccountId { get; private set; }
    public ShareAccount? ShareAccount { get; private set; }
    public ShareTransactionType Type { get; private set; }
    public decimal Amount { get; private set; }
    public int Units { get; private set; }
    public DateTime TransactionDateUtc { get; private set; }
    public string? Reference { get; private set; }

    private ShareTransaction()
    {
    }

    private ShareTransaction(Guid shareAccountId, ShareTransactionType type, decimal amount, int units, DateTime transactionDateUtc, string? reference)
    {
        ShareAccountId = shareAccountId;
        Type = type;
        Amount = amount;
        Units = units;
        TransactionDateUtc = transactionDateUtc;
        Reference = reference;
    }

    // Only ShareAccount may create a ShareTransaction: it is a child entity of that aggregate.
    internal static ShareTransaction Create(Guid shareAccountId, ShareTransactionType type, decimal amount, int units, DateTime transactionDateUtc, string? reference)
        => new(shareAccountId, type, amount, units, transactionDateUtc, reference);
}
