using SaccoCore.Application.Members.Commands.CreateMember;

namespace SaccoCore.Api.Tests.Validators;

public class CreateMemberCommandValidatorTests
{
    private readonly CreateMemberCommandValidator _validator = new();

    private static CreateMemberCommand ValidCommand() => new(
        FirstName: "Jane",
        LastName: "Wanjiru",
        NationalId: "12345678",
        PhoneNumber: "+254712345678",
        Email: "jane.wanjiru@example.com",
        DateOfBirth: new DateOnly(1990, 5, 17));

    [Fact]
    public void Validate_WithAllFieldsValid_HasNoErrors()
    {
        var result = _validator.Validate(ValidCommand());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithEmptyFirstName_HasError()
    {
        var command = ValidCommand() with { FirstName = "" };

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateMemberCommand.FirstName));
    }

    [Fact]
    public void Validate_WithFutureDateOfBirth_HasError()
    {
        var command = ValidCommand() with { DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)) };

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateMemberCommand.DateOfBirth));
    }

    [Fact]
    public void Validate_WithMalformedEmail_HasError()
    {
        var command = ValidCommand() with { Email = "not-an-email" };

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateMemberCommand.Email));
    }

    [Fact]
    public void Validate_WithNullEmail_HasNoError()
    {
        // Email is optional - the EmailAddress rule only applies when a value is present.
        var command = ValidCommand() with { Email = null };

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithNationalIdTooLong_HasError()
    {
        var command = ValidCommand() with { NationalId = new string('1', 21) };

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateMemberCommand.NationalId));
    }
}
