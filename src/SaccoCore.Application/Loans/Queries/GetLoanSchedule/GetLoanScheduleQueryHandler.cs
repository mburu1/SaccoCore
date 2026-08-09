using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Domain.Exceptions;

namespace SaccoCore.Application.Loans.Queries.GetLoanSchedule;

public class GetLoanScheduleQueryHandler : IRequestHandler<GetLoanScheduleQuery, IReadOnlyCollection<AmortizationScheduleEntryDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetLoanScheduleQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IReadOnlyCollection<AmortizationScheduleEntryDto>> Handle(GetLoanScheduleQuery request, CancellationToken cancellationToken)
    {
        var loanExists = await _context.Loans.AnyAsync(l => l.Id == request.LoanId, cancellationToken);
        if (!loanExists)
        {
            throw new NotFoundException("Loan not found.");
        }

        return await _context.Loans
            .Where(l => l.Id == request.LoanId)
            .SelectMany(l => l.AmortizationSchedule)
            .OrderBy(e => e.InstallmentNumber)
            .ProjectTo<AmortizationScheduleEntryDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
