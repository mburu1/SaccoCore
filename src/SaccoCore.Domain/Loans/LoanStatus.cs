namespace SaccoCore.Domain.Loans;

public enum LoanStatus
{
    Draft,
    PendingApproval,
    Approved,
    Rejected,
    Disbursed,
    Active,
    InArrears,
    Closed,
    WrittenOff
}
