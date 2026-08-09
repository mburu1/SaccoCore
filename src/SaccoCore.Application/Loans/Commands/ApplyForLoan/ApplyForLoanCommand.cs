using MediatR;

namespace SaccoCore.Application.Loans.Commands.ApplyForLoan;

/// <summary>
/// A guarantor's own pledged amount for this loan (decided by the loan officer/UI). This is
/// distinct from the guarantor's available capacity, which is computed separately and used to
/// check whether the nomination is even feasible before it's committed.
/// </summary>
public record GuarantorNomination(Guid MemberId, decimal GuaranteedAmount);

public record ApplyForLoanCommand(
    Guid MemberId,
    Guid LoanProductId,
    decimal PrincipalAmount,
    int TermMonths,
    IReadOnlyCollection<GuarantorNomination> Guarantors) : IRequest<Guid>;
