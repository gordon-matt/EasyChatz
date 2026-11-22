namespace EasyChatz.Data.Sqlite;

/// <summary>The SQLite context. Tables are prefixed with <c>EasyChatz_</c>.</summary>
public class EasyChatzDbContext(DbContextOptions<EasyChatzDbContext> options) : EasyChatzDbContextBase(options)
{
    /// <inheritdoc/>
    protected override bool SupportsSchemas => false;
}
