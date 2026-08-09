using MediatR;
using Microsoft.EntityFrameworkCore;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Domain.Exceptions;

namespace SaccoCore.Application.Savings.Commands.Deposit;

public class DepositCommandHandler : IRequestHandler<DepositCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;

    public DepositCommandHandler(IApplicationDbContext context, IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task Handle(DepositCommand request, CancellationToken cancellationToken)
    {
        var account = await _context.SavingsAccounts
            .SingleOrDefaultAsync(a => a.Id == request.SavingsAccountId, cancellationToken)
            ?? throw new NotFoundException("Savings account not found.");

        account.Deposit(request.Amount, request.Channel, _dateTimeProvider.UtcNow, request.Reference);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
