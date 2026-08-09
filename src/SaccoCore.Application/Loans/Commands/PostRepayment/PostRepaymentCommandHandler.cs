using MediatR;
using Microsoft.EntityFrameworkCore;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Domain.Exceptions;

namespace SaccoCore.Application.Loans.Commands.PostRepayment;

public class PostRepaymentCommandHandler : IRequestHandler<PostRepaymentCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;

    public PostRepaymentCommandHandler(IApplicationDbContext context, IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task Handle(PostRepaymentCommand request, CancellationToken cancellationToken)
    {
        // AmortizationSchedule/PenaltyCharges/Guarantors are all owned children that PostRepayment
        // may mutate (including releasing guarantors if the repayment closes the loan out), so all
        // three must be loaded for the domain method to see and update consistent, complete state.
        var loan = await _context.Loans
            .Include(l => l.AmortizationSchedule)
            .Include(l => l.PenaltyCharges)
            .Include(l => l.Guarantors)
            .SingleOrDefaultAsync(l => l.Id == request.LoanId, cancellationToken)
            ?? throw new NotFoundException("Loan not found.");

        loan.PostRepayment(request.Amount, request.Channel, _dateTimeProvider.UtcNow, request.Reference);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
