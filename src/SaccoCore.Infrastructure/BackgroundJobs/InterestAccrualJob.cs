using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Domain.Savings;

namespace SaccoCore.Infrastructure.BackgroundJobs;

/// <summary>
/// Daily job: accrues interest on active standard savings accounts. Interest is calculated as
/// the account's annual product rate spread evenly across the days in the current month.
/// </summary>
public class InterestAccrualJob
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ILogger<InterestAccrualJob> _logger;

    public InterestAccrualJob(IApplicationDbContext context, IDateTimeProvider dateTimeProvider, ILogger<InterestAccrualJob> logger)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
        _logger = logger;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var accounts = await _context.SavingsAccounts
            .Where(a => a.Status == SavingsAccountStatus.Active && a.Balance > 0)
            .Include(a => a.SavingsProduct)
            .ToListAsync(cancellationToken);

        var now = _dateTimeProvider.UtcNow;
        var daysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
        var accrualsPosted = 0;

        foreach (var account in accounts)
        {
            var rate = account.SavingsProduct?.InterestRate ?? 0m;
            if (rate <= 0)
            {
                continue;
            }

            var dailyInterest = Math.Round(account.Balance * (rate / 100m) / daysInMonth, 2, MidpointRounding.AwayFromZero);
            if (dailyInterest <= 0)
            {
                continue;
            }

            account.AccrueInterest(dailyInterest, now);
            accrualsPosted++;
        }

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation(
            "Interest accrual reviewed {AccountCount} active savings account(s) and posted {AccrualCount} accrual(s).",
            accounts.Count,
            accrualsPosted);
    }
}
