namespace SaccoCore.Application.Common.Interfaces;

/// <summary>
/// Generates human-facing sequential identifiers (member numbers, loan numbers, account numbers).
/// Implemented in Infrastructure, typically backed by a database sequence, so that number
/// allocation stays gap-free and safe under concurrent requests.
/// </summary>
public interface ISequenceNumberGenerator
{
    Task<string> NextAsync(string sequenceName, CancellationToken cancellationToken);
}

public static class SequenceNames
{
    public const string MemberNumber = "MemberNumber";
    public const string LoanNumber = "LoanNumber";
    public const string SavingsAccountNumber = "SavingsAccountNumber";
    public const string FixedDepositAccountNumber = "FixedDepositAccountNumber";
}
