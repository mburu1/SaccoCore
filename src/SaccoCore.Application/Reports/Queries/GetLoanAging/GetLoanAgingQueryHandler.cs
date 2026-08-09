using MediatR;
using Microsoft.EntityFrameworkCore;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Domain.Loans;

namespace SaccoCore.Application.Reports.Queries.GetLoanAging;

public class GetLoanAgingQueryHandler : IRequestHandler<GetLoanAgingQuery, IReadOnlyCollection<LoanAgingBucketDto>>
{
    private static readonly string[] BucketOrder = ["Current", "1-30 days", "31-60 days", "61-90 days", "90+ days"];

    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetLoanAgingQueryHandler(IApplicationDbContext context, IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<IReadOnlyCollection<LoanAgingBucketDto>> Handle(GetLoanAgingQuery request, CancellationToken cancellationToken)
    {
        var today = _dateTimeProvider.Today;

        var loans = await _context.Loans
            .Where(l => l.Status == LoanStatus.Active || l.Status == LoanStatus.InArrears)
            .Include(l => l.AmortizationSchedule)
            .Include(l => l.PenaltyCharges)
            .ToListAsync(cancellationToken);

        return loans
            .Select(l => new { Loan = l, Bucket = BucketFor(DaysPastDue(l, today)) })
            .GroupBy(x => x.Bucket)
            .Select(g => new LoanAgingBucketDto(g.Key, g.Count(), g.Sum(x => x.Loan.OutstandingBalance)))
            .OrderBy(dto => Array.IndexOf(BucketOrder, dto.Bucket))
            .ToList();
    }

    private static int DaysPastDue(Loan loan, DateOnly today)
    {
        var earliestOverdue = loan.AmortizationSchedule
            .Where(e => !e.IsPaid && e.DueDate < today)
            .OrderBy(e => e.DueDate)
            .FirstOrDefault();

        return earliestOverdue is null ? 0 : today.DayNumber - earliestOverdue.DueDate.DayNumber;
    }

    private static string BucketFor(int daysPastDue) => daysPastDue switch
    {
        <= 0 => "Current",
        <= 30 => "1-30 days",
        <= 60 => "31-60 days",
        <= 90 => "61-90 days",
        _ => "90+ days",
    };
}
