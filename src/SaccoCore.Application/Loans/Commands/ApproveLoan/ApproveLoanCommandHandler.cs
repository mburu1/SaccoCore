using MediatR;
using Microsoft.EntityFrameworkCore;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Domain.Exceptions;

namespace SaccoCore.Application.Loans.Commands.ApproveLoan;

public class ApproveLoanCommandHandler : IRequestHandler<ApproveLoanCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public ApproveLoanCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService, IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task Handle(ApproveLoanCommand request, CancellationToken cancellationToken)
    {
        var loan = await _context.Loans
            .Include(l => l.Approvals)
            .SingleOrDefaultAsync(l => l.Id == request.LoanId, cancellationToken)
            ?? throw new NotFoundException("Loan not found.");

        var approverUserId = _currentUserService.UserId
            ?? throw new InvalidOperationException("A checker identity is required to approve or reject a loan.");

        loan.RecordApproval(approverUserId, request.Approved, request.Comments, _dateTimeProvider.UtcNow);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
