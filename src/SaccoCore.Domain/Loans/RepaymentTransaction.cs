using SaccoCore.Domain.Common;
using SaccoCore.Domain.Payments;

namespace SaccoCore.Domain.Loans;

public class RepaymentTransaction : BaseEntity
{
    public Guid LoanId { get; private set; }
    public Loan? Loan { get; private set; }
    public decimal Amount { get; private set; }
    public decimal PrincipalPortion { get; private set; }
    public decimal InterestPortion { get; private set; }
    public decimal PenaltyPortion { get; private set; }
    public DateTime TransactionDateUtc { get; private set; }
    public PaymentChannel Channel { get; private set; }
    public string? Reference { get; private set; }

    private RepaymentTransaction()
    {
    }

    private RepaymentTransaction(
        Guid loanId,
        decimal amount,
        decimal principalPortion,
        decimal interestPortion,
        decimal penaltyPortion,
        DateTime transactionDateUtc,
        PaymentChannel channel,
        string? reference)
    {
        LoanId = loanId;
        Amount = amount;
        PrincipalPortion = principalPortion;
        InterestPortion = interestPortion;
        PenaltyPortion = penaltyPortion;
        TransactionDateUtc = transactionDateUtc;
        Channel = channel;
        Reference = reference;
    }

    // Only Loan may create a RepaymentTransaction: it is a child entity of the Loan aggregate.
    internal static RepaymentTransaction Create(
        Guid loanId,
        decimal amount,
        decimal principalPortion,
        decimal interestPortion,
        decimal penaltyPortion,
        DateTime transactionDateUtc,
        PaymentChannel channel,
        string? reference)
        => new(loanId, amount, principalPortion, interestPortion, penaltyPortion, transactionDateUtc, channel, reference);
}
