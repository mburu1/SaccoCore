using MediatR;

namespace SaccoCore.Application.Members.Commands.CreateMember;

public record CreateMemberCommand(
    string FirstName,
    string LastName,
    string NationalId,
    string PhoneNumber,
    string? Email,
    DateOnly DateOfBirth) : IRequest<Guid>;
