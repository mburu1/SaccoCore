using MediatR;

namespace SaccoCore.Application.Members.Queries.GetMemberBalance;

public record MemberBalanceDto(
    Guid MemberId,
    string MemberNumber,
    decimal ShareBalance,
    decimal SavingsBalance,
    decimal OutstandingLoanBalance);

public record GetMemberBalanceQuery(Guid MemberId) : IRequest<MemberBalanceDto>;
