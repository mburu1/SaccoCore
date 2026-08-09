using MediatR;
using SaccoCore.Domain.Payments;

namespace SaccoCore.Application.Savings.Commands.Deposit;

public record DepositCommand(Guid SavingsAccountId, decimal Amount, PaymentChannel Channel, string? Reference) : IRequest;
