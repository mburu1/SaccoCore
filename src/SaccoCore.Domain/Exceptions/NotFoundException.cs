namespace SaccoCore.Domain.Exceptions;

/// <summary>
/// A requested aggregate does not exist. Distinct from <see cref="DomainException"/> so the Api
/// can map it to 404 rather than the 422 used for genuine business rule violations.
/// </summary>
public class NotFoundException : DomainException
{
    public NotFoundException(string message) : base(message)
    {
    }
}
