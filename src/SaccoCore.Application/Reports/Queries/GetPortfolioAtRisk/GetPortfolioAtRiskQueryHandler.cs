using MediatR;
using Microsoft.EntityFrameworkCore;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Domain.Loans;

namespace SaccoCore.Application.Reports.Queries.GetPortfolioAtRisk;

public class GetPortfolioAtRiskQueryHandler : IRequestHandler<GetPortfolioAtRiskQuery, PortfolioAtRiskDto>
{
    private readonly IApplicationDbContext _context;

    public GetPortfolioAtRiskQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PortfolioAtRiskDto> Handle(GetPortfolioAtRiskQuery request, CancellationToken cancellationToken)
    {
        var loans = await _context.Loans
            .Where(l => l.Status == LoanStatus.Active || l.Status == LoanStatus.InArrears)
            .Include(l => l.AmortizationSchedule)
            .Include(l => l.PenaltyCharges)
            .ToListAsync(cancellationToken);

        var totalOutstanding = loans.Sum(l => l.OutstandingBalance);
        var atRiskAmount = loans.Where(l => l.Status == LoanStatus.InArrears).Sum(l => l.OutstandingBalance);
        var parRatio = totalOutstanding == 0m
            ? 0m
            : Math.Round(atRiskAmount / totalOutstanding, 4, MidpointRounding.AwayFromZero);

        return new PortfolioAtRiskDto(totalOutstanding, atRiskAmount, parRatio);
    }
}
