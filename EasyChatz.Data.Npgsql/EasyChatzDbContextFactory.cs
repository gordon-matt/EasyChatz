namespace EasyChatz.Data.Npgsql;

/// <summary>Builds PostgreSQL contexts. Migrations are taken from this assembly, in the <c>chatz</c> schema.</summary>
public class EasyChatzDbContextFactory(string connectionString) : IEasyChatzDbContextFactory
{
    private DbContextOptions<EasyChatzDbContext> Options => field ??= BuildOptions(connectionString);

    /// <summary><see cref="Constants.DatabaseProviders.Npgsql"/>.</summary>
    public string ProviderName => Constants.DatabaseProviders.Npgsql;

    /// <summary>A context for the connection string this factory was created with.</summary>
    /// <returns>A new context. The caller disposes it.</returns>
    public DbContext GetContext() => new EasyChatzDbContext(Options);

    /// <summary>A context for <paramref name="connectionString"/> only. The factory's own connection string is left unchanged.</summary>
    /// <param name="connectionString">The connection string for this context.</param>
    /// <returns>A new context. The caller disposes it.</returns>
    public DbContext GetContext(string connectionString) => new EasyChatzDbContext(BuildOptions(connectionString));

    internal static DbContextOptions<EasyChatzDbContext> BuildOptions(string connectionString)
    {
        var optionsBuilder = new DbContextOptionsBuilder<EasyChatzDbContext>();

        // The loaded assembly, not its name. A plugin is not on the host's load path, so
        // Assembly.Load of the name cannot see these migrations and the tables are never created.
        optionsBuilder.UseNpgsql(connectionString, npgsql => npgsql
            .MigrationsAssembly(typeof(EasyChatzDbContext).Assembly)
            .MigrationsHistoryTable(Constants.MigrationsHistoryTable, Constants.Schema));

        return optionsBuilder.Options;
    }
}
