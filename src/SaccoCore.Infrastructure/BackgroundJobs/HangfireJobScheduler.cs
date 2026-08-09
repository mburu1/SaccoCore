using Hangfire;

namespace SaccoCore.Infrastructure.BackgroundJobs;

public static class HangfireJobScheduler
{
    public static void ScheduleRecurringJobs()
    {
        RecurringJob.AddOrUpdate<ArrearsCalculationJob>(
            "arrears-calculation",
            job => job.RunAsync(CancellationToken.None),
            Cron.Daily);

        RecurringJob.AddOrUpdate<InterestAccrualJob>(
            "interest-accrual",
            job => job.RunAsync(CancellationToken.None),
            Cron.Daily);
    }
}
