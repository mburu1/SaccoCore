using Microsoft.EntityFrameworkCore;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Infrastructure.Persistence;

namespace SaccoCore.Infrastructure.Services;

/// <summary>
/// Allocates gap-free sequential numbers backed by the SequenceCounters table. Uses a single
/// atomic MERGE ... OUTPUT statement, with a HOLDLOCK hint, so concurrent callers never receive
/// the same value. Note: SQL Server's MERGE has a documented race on the very first insert of a
/// brand-new counter row under high concurrency; HOLDLOCK narrows this but doesn't eliminate it.
/// A production deployment that needs an ironclad guarantee should pre-seed the counters for all
/// known sequence names via a migration rather than relying purely on this WHEN NOT MATCHED path.
/// </summary>
public class SqlServerSequenceNumberGenerator : ISequenceNumberGenerator
{
    private readonly ApplicationDbContext _context;

    public SqlServerSequenceNumberGenerator(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> NextAsync(string sequenceName, CancellationToken cancellationToken)
    {
        // MERGE ... OUTPUT is not composable SQL, so it can't be chained with SingleAsync()
        // (EF Core tries to wrap it in an outer query to enforce the single-row cardinality,
        // which SQL Server rejects for a MERGE statement). ToListAsync() executes the raw SQL
        // as-is with no wrapping, so cardinality is asserted client-side instead.
        var rows = await _context.Database
            .SqlQuery<long>($@"
MERGE INTO SequenceCounters WITH (HOLDLOCK) AS target
USING (SELECT {sequenceName} AS Name) AS source
ON target.Name = source.Name
WHEN MATCHED THEN UPDATE SET CurrentValue = target.CurrentValue + 1
WHEN NOT MATCHED THEN INSERT (Name, CurrentValue) VALUES (source.Name, 1)
OUTPUT inserted.CurrentValue;")
            .ToListAsync(cancellationToken);

        return $"{Prefix(sequenceName)}{rows.Single():D6}";
    }

    private static string Prefix(string sequenceName) => sequenceName switch
    {
        SequenceNames.MemberNumber => "MEM",
        SequenceNames.LoanNumber => "LN",
        SequenceNames.SavingsAccountNumber => "SAV",
        SequenceNames.FixedDepositAccountNumber => "FD",
        _ => "SEQ",
    };
}
