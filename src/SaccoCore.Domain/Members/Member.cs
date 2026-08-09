using SaccoCore.Domain.Common;
using SaccoCore.Domain.Exceptions;
using SaccoCore.Domain.Guarantors;
using SaccoCore.Domain.Loans;
using SaccoCore.Domain.Savings;
using SaccoCore.Domain.Shares;

namespace SaccoCore.Domain.Members;

public class Member : AuditableEntity, IAggregateRoot
{
    private const int MinimumAgeYears = 18;

    private readonly List<NextOfKin> _nextsOfKin = [];
    private readonly List<ShareAccount> _shareAccounts = [];
    private readonly List<SavingsAccount> _savingsAccounts = [];
    private readonly List<Loan> _loans = [];
    private readonly List<Guarantor> _guarantorEngagements = [];

    public string MemberNumber { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string NationalId { get; private set; }
    public string PhoneNumber { get; private set; }
    public string? Email { get; private set; }
    public DateOnly DateOfBirth { get; private set; }
    public DateOnly DateJoined { get; private set; }
    public MemberStatus Status { get; private set; }

    public string FullName => $"{FirstName} {LastName}";

    /// <summary>
    /// Next of kin are owned by this aggregate, so this collection is always safe to inspect.
    /// ShareAccounts/SavingsAccounts/Loans/GuarantorEngagements are separate aggregate roots
    /// referenced only for read-side navigation: they reflect only what the caller chose to load.
    /// </summary>
    public IReadOnlyCollection<NextOfKin> NextsOfKin => _nextsOfKin.AsReadOnly();
    public IReadOnlyCollection<ShareAccount> ShareAccounts => _shareAccounts.AsReadOnly();
    public IReadOnlyCollection<SavingsAccount> SavingsAccounts => _savingsAccounts.AsReadOnly();
    public IReadOnlyCollection<Loan> Loans => _loans.AsReadOnly();
    public IReadOnlyCollection<Guarantor> GuarantorEngagements => _guarantorEngagements.AsReadOnly();

    private Member()
    {
        MemberNumber = null!;
        FirstName = null!;
        LastName = null!;
        NationalId = null!;
        PhoneNumber = null!;
    }

    private Member(
        string memberNumber,
        string firstName,
        string lastName,
        string nationalId,
        string phoneNumber,
        string? email,
        DateOnly dateOfBirth,
        DateOnly dateJoined)
    {
        MemberNumber = memberNumber;
        FirstName = firstName;
        LastName = lastName;
        NationalId = nationalId;
        PhoneNumber = phoneNumber;
        Email = email;
        DateOfBirth = dateOfBirth;
        DateJoined = dateJoined;
        Status = MemberStatus.PendingKyc;
    }

    public static Member Register(
        string memberNumber,
        string firstName,
        string lastName,
        string nationalId,
        string phoneNumber,
        string? email,
        DateOnly dateOfBirth,
        DateOnly today)
    {
        Guard.AgainstNullOrWhiteSpace(memberNumber, nameof(memberNumber));
        Guard.AgainstNullOrWhiteSpace(firstName, nameof(firstName));
        Guard.AgainstNullOrWhiteSpace(lastName, nameof(lastName));
        Guard.AgainstNullOrWhiteSpace(nationalId, nameof(nationalId));
        Guard.AgainstNullOrWhiteSpace(phoneNumber, nameof(phoneNumber));

        if (!string.IsNullOrWhiteSpace(email) && !email.Contains('@'))
        {
            throw new DomainException("Email address is not valid.");
        }

        if (CalculateAge(dateOfBirth, today) < MinimumAgeYears)
        {
            throw new DomainException($"Member must be at least {MinimumAgeYears} years old to join.");
        }

        return new Member(
            memberNumber.Trim(),
            firstName.Trim(),
            lastName.Trim(),
            nationalId.Trim(),
            phoneNumber.Trim(),
            email?.Trim(),
            dateOfBirth,
            today);
    }

    public NextOfKin AddNextOfKin(string fullName, string relationship, string phoneNumber, string? nationalId)
    {
        var nextOfKin = NextOfKin.Create(Id, fullName, relationship, phoneNumber, nationalId);
        _nextsOfKin.Add(nextOfKin);
        return nextOfKin;
    }

    public void RemoveNextOfKin(Guid nextOfKinId)
    {
        var existing = _nextsOfKin.FirstOrDefault(n => n.Id == nextOfKinId)
            ?? throw new DomainException("Next of kin not found for this member.");

        _nextsOfKin.Remove(existing);
    }

    public void CompleteKyc()
    {
        if (Status != MemberStatus.PendingKyc)
        {
            throw new DomainException($"Cannot complete KYC for a member in {Status} status.");
        }

        if (_nextsOfKin.Count == 0)
        {
            throw new DomainException("At least one next of kin is required before KYC can be completed.");
        }

        Status = MemberStatus.Active;
    }

    public void Suspend()
    {
        if (Status == MemberStatus.Exited)
        {
            throw new DomainException("Cannot suspend a member who has already exited.");
        }

        Status = MemberStatus.Suspended;
    }

    public void Reactivate()
    {
        if (Status is not (MemberStatus.Suspended or MemberStatus.Dormant))
        {
            throw new DomainException($"Cannot reactivate a member from {Status} status.");
        }

        Status = MemberStatus.Active;
    }

    public void MarkDormant()
    {
        if (Status != MemberStatus.Active)
        {
            throw new DomainException($"Cannot mark a member dormant from {Status} status.");
        }

        Status = MemberStatus.Dormant;
    }

    /// <summary>
    /// Whether the member has outstanding loan obligations is a cross-aggregate fact the caller
    /// must establish with a proper query (Loans are a separate aggregate and may not be loaded
    /// on this instance), so it is taken as an explicit precondition rather than inferred here.
    /// </summary>
    public void Exit(bool hasOutstandingLoanObligations)
    {
        if (hasOutstandingLoanObligations)
        {
            throw new DomainException("Cannot exit a member with active or pending loan obligations.");
        }

        Status = MemberStatus.Exited;
    }

    private static int CalculateAge(DateOnly dateOfBirth, DateOnly asOf)
    {
        var age = asOf.Year - dateOfBirth.Year;
        if (dateOfBirth > asOf.AddYears(-age))
        {
            age--;
        }

        return age;
    }
}
