using SaccoCore.Domain.Common;

namespace SaccoCore.Domain.Loans;

public class AmortizationScheduleEntry : BaseEntity
{
    public Guid LoanId { get; private set; }
    public Loan? Loan { get; private set; }
    public int InstallmentNumber { get; private set; }
    public DateOnly DueDate { get; private set; }
    public decimal PrincipalDue { get; private set; }
    public decimal InterestDue { get; private set; }
    public decimal TotalDue { get; private set; }
    public decimal OutstandingBalance { get; private set; }
    public decimal PrincipalPaid { get; private set; }
    public decimal InterestPaid { get; private set; }
    public bool IsPaid { get; private set; }

    internal decimal RemainingDue => TotalDue - PrincipalPaid - InterestPaid;

    private AmortizationScheduleEntry()
    {
    }

    private AmortizationScheduleEntry(Guid loanId, int installmentNumber, DateOnly dueDate, decimal principalDue, decimal interestDue, decimal outstandingBalance)
    {
        LoanId = loanId;
        InstallmentNumber = installmentNumber;
        DueDate = dueDate;
        PrincipalDue = principalDue;
        InterestDue = interestDue;
        TotalDue = principalDue + interestDue;
        OutstandingBalance = outstandingBalance;
    }

    // Only Loan may create schedule entries: they are child entities of the Loan aggregate.
    internal static AmortizationScheduleEntry Create(Guid loanId, int installmentNumber, DateOnly dueDate, decimal principalDue, decimal interestDue, decimal outstandingBalance)
        => new(loanId, installmentNumber, dueDate, principalDue, interestDue, outstandingBalance);

    /// <summary>
    /// Applies a payment, interest first then principal, and returns any leftover amount that
    /// could not be absorbed by this installment (to be applied to the next due installment).
    /// </summary>
    internal decimal ApplyPayment(decimal amount)
    {
        if (IsPaid || amount <= 0)
        {
            return amount;
        }

        var remainingInterest = InterestDue - InterestPaid;
        var interestPortion = Math.Min(amount, remainingInterest);
        InterestPaid += interestPortion;
        amount -= interestPortion;

        var remainingPrincipal = PrincipalDue - PrincipalPaid;
        var principalPortion = Math.Min(amount, remainingPrincipal);
        PrincipalPaid += principalPortion;
        amount -= principalPortion;

        if (RemainingDue <= 0m)
        {
            IsPaid = true;
        }

        return amount;
    }
}
