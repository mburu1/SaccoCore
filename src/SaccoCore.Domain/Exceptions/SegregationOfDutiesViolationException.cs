namespace SaccoCore.Domain.Exceptions;

public class SegregationOfDutiesViolationException : DomainException
{
    public SegregationOfDutiesViolationException(string message) : base(message)
    {
    }
}
