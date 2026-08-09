using SaccoCore.Domain.Common;
using SaccoCore.Domain.Members;

namespace SaccoCore.Domain.Guarantors;

/// <summary>
/// Snapshot of a member's guaranteeing capacity as of a point in time:
/// AvailableGuaranteeCapacity = (Shares x GuarantorMultiplier) - SUM(ActiveGuaranteedAmounts).
/// Produced only by <see cref="GuarantorCapacityCalculator"/>.
/// </summary>
public class GuarantorLiability : BaseEntity
{
    public Guid MemberId { get; private set; }
    public Member? Member { get; private set; }
    public decimal TotalGuaranteeCapacity { get; private set; }
    public decimal CommittedGuaranteedAmount { get; private set; }
    public decimal AvailableGuaranteeCapacity { get; private set; }
    public DateTime AsOfUtc { get; private set; }

    private GuarantorLiability()
    {
    }

    private GuarantorLiability(Guid memberId, decimal totalGuaranteeCapacity, decimal committedGuaranteedAmount, DateTime asOfUtc)
    {
        MemberId = memberId;
        TotalGuaranteeCapacity = totalGuaranteeCapacity;
        CommittedGuaranteedAmount = committedGuaranteedAmount;
        AvailableGuaranteeCapacity = totalGuaranteeCapacity - committedGuaranteedAmount;
        AsOfUtc = asOfUtc;
    }

    internal static GuarantorLiability Snapshot(Guid memberId, decimal totalGuaranteeCapacity, decimal committedGuaranteedAmount, DateTime asOfUtc)
        => new(memberId, totalGuaranteeCapacity, committedGuaranteedAmount, asOfUtc);
}
