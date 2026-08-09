using MediatR;

namespace SaccoCore.Application.Members.Queries.GetMemberById;

public record MemberDto(
    Guid Id,
    string MemberNumber,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string Status);

public record GetMemberByIdQuery(Guid MemberId) : IRequest<MemberDto?>;
