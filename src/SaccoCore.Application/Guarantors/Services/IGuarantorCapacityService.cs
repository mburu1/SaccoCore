namespace SaccoCore.Application.Guarantors.Services;

public record GuarantorCapacityResult(Guid MemberId, decimal TotalCapacity, decimal CommittedAmount, decimal AvailableCapacity);

/// <summary>
/// AvailableGuaranteeCapacity = (Shares x GuarantorMultiplier) - SUM(ActiveGuaranteedAmounts).
/// The guarantor multiplier is defined per loan product, not per member, so callers supply the
/// multiplier of the specific product the capacity is being evaluated against.
/// </summary>
public interface IGuarantorCapacityService
{
    Task<GuarantorCapacityResult> GetAvailableCapacityAsync(Guid memberId, decimal guarantorMultiplier, CancellationToken cancellationToken);

    Task<bool> HasSufficientCapacityAsync(Guid memberId, decimal guarantorMultiplier, decimal requestedAmount, CancellationToken cancellationToken);
}
