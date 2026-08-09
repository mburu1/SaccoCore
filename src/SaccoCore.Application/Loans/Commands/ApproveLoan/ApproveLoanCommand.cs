using MediatR;

namespace SaccoCore.Application.Loans.Commands.ApproveLoan;

/// <summary>
/// The approver (checker) identity is intentionally not part of this command - it is taken from
/// the authenticated caller (<see cref="Common.Interfaces.ICurrentUserService"/>) in the handler,
/// so a client cannot spoof who performed the approval.
/// </summary>
public record ApproveLoanCommand(Guid LoanId, bool Approved, string? Comments) : IRequest;
