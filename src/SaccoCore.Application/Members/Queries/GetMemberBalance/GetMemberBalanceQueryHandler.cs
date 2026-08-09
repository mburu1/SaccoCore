using MediatR;
using Microsoft.EntityFrameworkCore;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Domain.Exceptions;
using SaccoCore.Domain.Loans;
using SaccoCore.Domain.Savings;

namespace SaccoCore.Application.Members.Queries.GetMemberBalance;

public class GetMemberBalanceQueryHandler : IRequestHandler<GetMemberBalanceQuery, MemberBalanceDto>
{
    private static readonly LoanStatus[] OutstandingLoanStatuses = [LoanStatus.Active, LoanStatus.InArrears];

    private readonly IApplicationDbContext _context;

    public GetMemberBalanceQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MemberBalanceDto> Handle(GetMemberBalanceQuery request, CancellationToken cancellationToken)
    {
        var member = await _context.Members.FindAsync([request.MemberId], cancellationToken)
            ?? throw new NotFoundException("Member not found.");

        var shareBalance = await _context.ShareAccounts
            .Where(s => s.MemberId == request.MemberId)
            .SumAsync(s => s.ShareBalance, cancellationToken);

        var savingsBalance = await _context.SavingsAccounts
            .Where(s => s.MemberId == request.MemberId && s.Status != SavingsAccountStatus.Closed)
            .SumAsync(s => s.Balance, cancellationToken);

        // OutstandingBalance is a computed Domain property over owned child collections, so the
        // schedule/penalties must be loaded rather than summed in the SQL projection.
        var openLoans = await _context.Loans
            .Where(l => l.MemberId == request.MemberId && OutstandingLoanStatuses.Contains(l.Status))
            .Include(l => l.AmortizationSchedule)
            .Include(l => l.PenaltyCharges)
            .ToListAsync(cancellationToken);

        var outstandingLoanBalance = openLoans.Sum(l => l.OutstandingBalance);

        return new MemberBalanceDto(member.Id, member.MemberNumber, shareBalance, savingsBalance, outstandingLoanBalance);
    }
}
