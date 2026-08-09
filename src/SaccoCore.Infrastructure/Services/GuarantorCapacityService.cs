using Microsoft.EntityFrameworkCore;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Application.Guarantors.Services;
using SaccoCore.Domain.Guarantors;

namespace SaccoCore.Infrastructure.Services;

public class GuarantorCapacityService : IGuarantorCapacityService
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GuarantorCapacityService(IApplicationDbContext context, IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<GuarantorCapacityResult> GetAvailableCapacityAsync(Guid memberId, decimal guarantorMultiplier, CancellationToken cancellationToken)
    {
        var shareBalance = await _context.ShareAccounts
            .Where(s => s.MemberId == memberId)
            .SumAsync(s => s.ShareBalance, cancellationToken);

        var activeGuarantees = await _context.Guarantors
            .Where(g => g.MemberId == memberId && g.Status == GuarantorStatus.Active)
            .ToListAsync(cancellationToken);

        var liability = GuarantorCapacityCalculator.Calculate(
            memberId,
            shareBalance,
            guarantorMultiplier,
            activeGuarantees,
            _dateTimeProvider.UtcNow);

        return new GuarantorCapacityResult(
            liability.MemberId,
            liability.TotalGuaranteeCapacity,
            liability.CommittedGuaranteedAmount,
            liability.AvailableGuaranteeCapacity);
    }

    public async Task<bool> HasSufficientCapacityAsync(Guid memberId, decimal guarantorMultiplier, decimal requestedAmount, CancellationToken cancellationToken)
    {
        var capacity = await GetAvailableCapacityAsync(memberId, guarantorMultiplier, cancellationToken);
        return capacity.AvailableCapacity >= requestedAmount;
    }
}
