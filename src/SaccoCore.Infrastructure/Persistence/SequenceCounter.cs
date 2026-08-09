namespace SaccoCore.Infrastructure.Persistence;

/// <summary>
/// Backing store for <see cref="Services.SqlServerSequenceNumberGenerator"/>. This is an
/// infrastructure-only concept (not part of the Domain model), so it is deliberately not
/// exposed on <see cref="Application.Common.Interfaces.IApplicationDbContext"/>.
/// </summary>
public class SequenceCounter
{
    public string Name { get; set; } = string.Empty;
    public long CurrentValue { get; set; }
}
