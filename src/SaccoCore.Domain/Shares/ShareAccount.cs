using SaccoCore.Domain.Common;
using SaccoCore.Domain.Exceptions;
using SaccoCore.Domain.Members;

namespace SaccoCore.Domain.Shares;

public class ShareAccount : AuditableEntity, IAggregateRoot
{
    private readonly List<ShareTransaction> _transactions = [];

    public Guid MemberId { get; private set; }
    public Member? Member { get; private set; }
    public decimal ShareBalance { get; private set; }
    public int ShareUnits { get; private set; }

    public IReadOnlyCollection<ShareTransaction> Transactions => _transactions.AsReadOnly();

    private ShareAccount()
    {
    }

    private ShareAccount(Guid memberId)
    {
        MemberId = memberId;
        ShareBalance = 0m;
        ShareUnits = 0;
    }

    public static ShareAccount Open(Guid memberId)
    {
        if (memberId == Guid.Empty)
        {
            throw new DomainException("A share account must belong to a valid member.");
        }

        return new ShareAccount(memberId);
    }

    public ShareTransaction PurchaseShares(int units, decimal amountPerUnit, DateTime transactionDateUtc, string? reference = null)
    {
        Guard.AgainstNegativeOrZero(units, nameof(units));
        Guard.AgainstNegativeOrZero(amountPerUnit, nameof(amountPerUnit));

        var amount = units * amountPerUnit;
        var transaction = ShareTransaction.Create(Id, ShareTransactionType.Purchase, amount, units, transactionDateUtc, reference);

        _transactions.Add(transaction);
        ShareUnits += units;
        ShareBalance += amount;

        return transaction;
    }

    public ShareTransaction WithdrawShares(int units, decimal amountPerUnit, DateTime transactionDateUtc, string? reference = null)
    {
        Guard.AgainstNegativeOrZero(units, nameof(units));
        Guard.AgainstNegativeOrZero(amountPerUnit, nameof(amountPerUnit));

        if (units > ShareUnits)
        {
            throw new DomainException("Cannot withdraw more share units than the member currently holds.");
        }

        var amount = units * amountPerUnit;
        var transaction = ShareTransaction.Create(Id, ShareTransactionType.Withdrawal, amount, units, transactionDateUtc, reference);

        _transactions.Add(transaction);
        ShareUnits -= units;
        ShareBalance -= amount;

        return transaction;
    }
}
