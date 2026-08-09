using SaccoCore.Domain.Common;
using SaccoCore.Domain.Loans;
using SaccoCore.Domain.Members;

namespace SaccoCore.Domain.Guarantors;

public enum GuarantorStatus
{
    Active,
    Released,
}

public class Guarantor : BaseEntity
{
    public Guid LoanId { get; private set; }
    public Loan? Loan { get; private set; }
    public Guid MemberId { get; private set; }
    public Member? Member { get; private set; }
    public decimal GuaranteedAmount { get; private set; }
    public GuarantorStatus Status { get; private set; }
    public DateTime GuaranteedAtUtc { get; private set; }

    private Guarantor()
    {
    }

    private Guarantor(Guid loanId, Guid memberId, decimal guaranteedAmount, DateTime guaranteedAtUtc)
    {
        LoanId = loanId;
        MemberId = memberId;
        GuaranteedAmount = guaranteedAmount;
        GuaranteedAtUtc = guaranteedAtUtc;
        Status = GuarantorStatus.Active;
    }

    // Only Loan may create a Guarantor commitment: it is a child entity of the Loan aggregate.
    internal static Guarantor Create(Guid loanId, Guid memberId, decimal guaranteedAmount, DateTime guaranteedAtUtc)
    {
        Guard.AgainstNegativeOrZero(guaranteedAmount, nameof(guaranteedAmount));
        return new Guarantor(loanId, memberId, guaranteedAmount, guaranteedAtUtc);
    }

    // Called by Loan when it closes or writes off, releasing the guarantor's committed capacity.
    internal void Release()
    {
        Status = GuarantorStatus.Released;
    }
}
