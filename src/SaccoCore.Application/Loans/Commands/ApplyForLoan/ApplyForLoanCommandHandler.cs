using MediatR;
using Microsoft.EntityFrameworkCore;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Application.Guarantors.Services;
using SaccoCore.Domain.Exceptions;
using SaccoCore.Domain.Loans;
using SaccoCore.Domain.Loans.Policies;
using SaccoCore.Domain.Members;

namespace SaccoCore.Application.Loans.Commands.ApplyForLoan;

public class ApplyForLoanCommandHandler : IRequestHandler<ApplyForLoanCommand, Guid>
{
    private static readonly LoanStatus[] OpenLoanStatuses =
    [
        LoanStatus.PendingApproval,
        LoanStatus.Approved,
        LoanStatus.Active,
        LoanStatus.InArrears,
    ];

    private readonly IApplicationDbContext _context;
    private readonly IGuarantorCapacityService _guarantorCapacityService;
    private readonly ISequenceNumberGenerator _sequenceNumberGenerator;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public ApplyForLoanCommandHandler(
        IApplicationDbContext context,
        IGuarantorCapacityService guarantorCapacityService,
        ISequenceNumberGenerator sequenceNumberGenerator,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _guarantorCapacityService = guarantorCapacityService;
        _sequenceNumberGenerator = sequenceNumberGenerator;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Guid> Handle(ApplyForLoanCommand request, CancellationToken cancellationToken)
    {
        var member = await _context.Members.FindAsync([request.MemberId], cancellationToken)
            ?? throw new NotFoundException("Member not found.");

        if (member.Status != MemberStatus.Active)
        {
            throw new DomainException("Only active members may apply for a loan.");
        }

        var loanProduct = await _context.LoanProducts.FindAsync([request.LoanProductId], cancellationToken)
            ?? throw new NotFoundException("Loan product not found.");

        var shareBalance = await _context.ShareAccounts
            .Where(s => s.MemberId == request.MemberId)
            .SumAsync(s => s.ShareBalance, cancellationToken);

        var existingExposure = await CalculateExistingExposureAsync(request.MemberId, cancellationToken);

        var guarantorCapacities = new List<decimal>(request.Guarantors.Count);
        foreach (var nomination in request.Guarantors)
        {
            var capacity = await _guarantorCapacityService.GetAvailableCapacityAsync(nomination.MemberId, loanProduct.GuarantorMultiplier, cancellationToken);
            guarantorCapacities.Add(capacity.AvailableCapacity);
        }

        var eligibility = LoanEligibilityPolicy.Evaluate(new LoanEligibilityContext(
            request.PrincipalAmount,
            shareBalance,
            loanProduct.SharesMultiplier,
            loanProduct.GuarantorMultiplier,
            loanProduct.MinGuarantors,
            existingExposure,
            guarantorCapacities));

        if (!eligibility.IsEligible)
        {
            throw new DomainException(eligibility.Detail ?? "The loan application does not meet the eligibility rules for this product.");
        }

        var submittedBy = _currentUserService.UserId
            ?? throw new InvalidOperationException("A loan application must be submitted by an authenticated user.");

        var loanNumber = await _sequenceNumberGenerator.NextAsync(SequenceNames.LoanNumber, cancellationToken);
        var loan = Loan.Apply(loanNumber, request.MemberId, loanProduct, request.PrincipalAmount, request.TermMonths, submittedBy);

        var now = _dateTimeProvider.UtcNow;
        foreach (var nomination in request.Guarantors)
        {
            loan.AddGuarantor(nomination.MemberId, nomination.GuaranteedAmount, now);
        }

        loan.Submit();

        _context.Loans.Add(loan);
        await _context.SaveChangesAsync(cancellationToken);

        return loan.Id;
    }

    private async Task<decimal> CalculateExistingExposureAsync(Guid memberId, CancellationToken cancellationToken)
    {
        var loans = await _context.Loans
            .Where(l => l.MemberId == memberId && OpenLoanStatuses.Contains(l.Status))
            .Include(l => l.AmortizationSchedule)
            .ToListAsync(cancellationToken);

        return loans.Sum(l => l.Status is LoanStatus.Active or LoanStatus.InArrears ? l.OutstandingPrincipal : l.PrincipalAmount);
    }
}
