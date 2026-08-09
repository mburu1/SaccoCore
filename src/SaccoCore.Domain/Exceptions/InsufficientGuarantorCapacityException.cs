namespace SaccoCore.Domain.Exceptions;

public class InsufficientGuarantorCapacityException : DomainException
{
    public InsufficientGuarantorCapacityException(string message) : base(message)
    {
    }
}
