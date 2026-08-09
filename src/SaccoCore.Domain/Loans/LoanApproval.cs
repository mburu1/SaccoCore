using SaccoCore.Domain.Common;

namespace SaccoCore.Domain.Loans;

public enum ApprovalDecision
{
    Approved,
    Rejected,
}

public class LoanApproval : BaseEntity
{
    public Guid LoanId { get; private set; }
    public Loan? Loan { get; private set; }
    public int ApprovalLevel { get; private set; }
    public string ApproverUserId { get; private set; }
    public ApprovalDecision Decision { get; private set; }
    public string? Comments { get; private set; }
    public DateTime DecisionDateUtc { get; private set; }

    private LoanApproval()
    {
        ApproverUserId = null!;
    }

    private LoanApproval(Guid loanId, int approvalLevel, string approverUserId, ApprovalDecision decision, string? comments, DateTime decisionDateUtc)
    {
        LoanId = loanId;
        ApprovalLevel = approvalLevel;
        ApproverUserId = approverUserId;
        Decision = decision;
        Comments = comments;
        DecisionDateUtc = decisionDateUtc;
    }

    // Only Loan may create a LoanApproval: it is a child entity of the Loan aggregate,
    // and the maker-checker segregation rule is enforced by Loan.RecordApproval.
    internal static LoanApproval Create(Guid loanId, int approvalLevel, string approverUserId, ApprovalDecision decision, string? comments, DateTime decisionDateUtc)
        => new(loanId, approvalLevel, approverUserId, decision, comments, decisionDateUtc);
}
