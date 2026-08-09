using MediatR;
using SaccoCore.Domain.Payments;

namespace SaccoCore.Application.Loans.Commands.PostRepayment;

public record PostRepaymentCommand(Guid LoanId, decimal Amount, PaymentChannel Channel, string? Reference) : IRequest;
