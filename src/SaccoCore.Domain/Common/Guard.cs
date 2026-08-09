using SaccoCore.Domain.Exceptions;

namespace SaccoCore.Domain.Common;

internal static class Guard
{
    public static void AgainstNullOrWhiteSpace(string? value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException($"'{paramName}' must not be empty.");
        }
    }

    public static void AgainstNegativeOrZero(decimal value, string paramName)
    {
        if (value <= 0)
        {
            throw new DomainException($"'{paramName}' must be greater than zero.");
        }
    }

    public static void AgainstNegativeOrZero(int value, string paramName)
    {
        if (value <= 0)
        {
            throw new DomainException($"'{paramName}' must be greater than zero.");
        }
    }

    public static void AgainstNegative(decimal value, string paramName)
    {
        if (value < 0)
        {
            throw new DomainException($"'{paramName}' must not be negative.");
        }
    }
}
