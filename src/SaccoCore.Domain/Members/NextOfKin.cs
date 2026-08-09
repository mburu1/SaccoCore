using SaccoCore.Domain.Common;

namespace SaccoCore.Domain.Members;

public class NextOfKin : BaseEntity
{
    public Guid MemberId { get; private set; }
    public Member? Member { get; private set; }
    public string FullName { get; private set; }
    public string Relationship { get; private set; }
    public string PhoneNumber { get; private set; }
    public string? NationalId { get; private set; }

    private NextOfKin()
    {
        FullName = null!;
        Relationship = null!;
        PhoneNumber = null!;
    }

    private NextOfKin(Guid memberId, string fullName, string relationship, string phoneNumber, string? nationalId)
    {
        MemberId = memberId;
        FullName = fullName;
        Relationship = relationship;
        PhoneNumber = phoneNumber;
        NationalId = nationalId;
    }

    // Only Member may create a NextOfKin: it is a child entity within the Member aggregate boundary.
    internal static NextOfKin Create(Guid memberId, string fullName, string relationship, string phoneNumber, string? nationalId)
    {
        Guard.AgainstNullOrWhiteSpace(fullName, nameof(fullName));
        Guard.AgainstNullOrWhiteSpace(relationship, nameof(relationship));
        Guard.AgainstNullOrWhiteSpace(phoneNumber, nameof(phoneNumber));

        return new NextOfKin(memberId, fullName.Trim(), relationship.Trim(), phoneNumber.Trim(), nationalId?.Trim());
    }
}
