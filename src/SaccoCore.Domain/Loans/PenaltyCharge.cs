using SaccoCore.Domain.Common;

namespace SaccoCore.Domain.Loans;

public class PenaltyCharge : BaseEntity
{
    public Guid LoanId { get; private set; }
    public Loan? Loan { get; private set; }
    public decimal Amount { get; private set; }
    public decimal AmountPaid { get; private set; }
    public DateOnly ChargeDate { get; private set; }
    public string Reason { get; private set; }
    public bool IsWaived { get; private set; }

    public decimal OutstandingAmount => IsWaived ? 0m : Amount - AmountPaid;

    private PenaltyCharge()
    {
        Reason = null!;
    }

    private PenaltyCharge(Guid loanId, decimal amount, DateOnly chargeDate, string reason)
    {
        LoanId = loanId;
        Amount = amount;
        ChargeDate = chargeDate;
        Reason = reason;
    }

    // Only Loan may create a PenaltyCharge: it is a child entity of the Loan aggregate.
    internal static PenaltyCharge Create(Guid loanId, decimal amount, DateOnly chargeDate, string reason)
    {
        Guard.AgainstNegativeOrZero(amount, nameof(amount));
        Guard.AgainstNullOrWhiteSpace(reason, nameof(reason));

        return new PenaltyCharge(loanId, amount, chargeDate, reason.Trim());
    }

    internal decimal ApplyPayment(decimal amount)
    {
        if (IsWaived || amount <= 0)
        {
            return amount;
        }

        var applied = Math.Min(amount, OutstandingAmount);
        AmountPaid += applied;
        return amount - applied;
    }

    internal void Waive() => IsWaived = true;
}
