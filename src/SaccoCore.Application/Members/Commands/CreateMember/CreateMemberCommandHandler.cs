using MediatR;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Domain.Members;

namespace SaccoCore.Application.Members.Commands.CreateMember;

public class CreateMemberCommandHandler : IRequestHandler<CreateMemberCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ISequenceNumberGenerator _sequenceNumberGenerator;
    private readonly IDateTimeProvider _dateTimeProvider;

    public CreateMemberCommandHandler(
        IApplicationDbContext context,
        ISequenceNumberGenerator sequenceNumberGenerator,
        IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _sequenceNumberGenerator = sequenceNumberGenerator;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Guid> Handle(CreateMemberCommand request, CancellationToken cancellationToken)
    {
        var memberNumber = await _sequenceNumberGenerator.NextAsync(SequenceNames.MemberNumber, cancellationToken);

        var member = Member.Register(
            memberNumber,
            request.FirstName,
            request.LastName,
            request.NationalId,
            request.PhoneNumber,
            request.Email,
            request.DateOfBirth,
            _dateTimeProvider.Today);

        _context.Members.Add(member);
        await _context.SaveChangesAsync(cancellationToken);

        return member.Id;
    }
}
