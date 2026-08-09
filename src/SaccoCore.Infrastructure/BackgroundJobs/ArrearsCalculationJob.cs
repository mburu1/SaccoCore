using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Domain.Loans;

namespace SaccoCore.Infrastructure.BackgroundJobs;

/// <summary>
/// Daily job: finds active/in-arrears loans with overdue unpaid installments and charges a late
/// payment penalty (per the loan product's penalty rate) for each newly-overdue installment.
/// </summary>
public class ArrearsCalculationJob
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ILogger<ArrearsCalculationJob> _logger;

    public ArrearsCalculationJob(IApplicationDbContext context, IDateTimeProvider dateTimeProvider, ILogger<ArrearsCalculationJob> logger)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
        _logger = logger;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var today = _dateTimeProvider.Today;

        var loans = await _context.Loans
            .Where(l => l.Status == LoanStatus.Active || l.Status == LoanStatus.InArrears)
            .Include(l => l.AmortizationSchedule)
            .Include(l => l.PenaltyCharges)
            .Include(l => l.LoanProduct)
            .ToListAsync(cancellationToken);

        var penaltiesCharged = 0;

        foreach (var loan in loans)
        {
            var penaltyRate = loan.LoanProduct?.PenaltyRate ?? 0m;
            if (penaltyRate <= 0)
            {
                continue;
            }

            var overdueInstallments = loan.AmortizationSchedule.Where(e => !e.IsPaid && e.DueDate < today);

            foreach (var installment in overdueInstallments)
            {
                var reason = BuildReason(installment.InstallmentNumber);
                var alreadyChargedToday = loan.PenaltyCharges.Any(p => p.ChargeDate == today && p.Reason == reason);
                if (alreadyChargedToday)
                {
                    continue;
                }

                var remainingDue = installment.TotalDue - installment.PrincipalPaid - installment.InterestPaid;
                var penaltyAmount = Math.Round(remainingDue * penaltyRate / 100m, 2, MidpointRounding.AwayFromZero);
                if (penaltyAmount <= 0)
                {
                    continue;
                }

                loan.ApplyPenalty(penaltyAmount, reason, today);
                penaltiesCharged++;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation(
            "Arrears calculation reviewed {LoanCount} loan(s) and charged {PenaltyCount} penalty/penalties.",
            loans.Count,
            penaltiesCharged);
    }

    private static string BuildReason(int installmentNumber) => $"Late payment penalty for installment #{installmentNumber}";
}
