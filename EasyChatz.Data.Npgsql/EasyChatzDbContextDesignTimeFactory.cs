using Microsoft.EntityFrameworkCore.Design;

namespace EasyChatz.Data.Npgsql;

/// <summary>Used by <c>dotnet ef</c> so migrations can be generated without a running PostgreSQL server.</summary>
public class EasyChatzDbContextDesignTimeFactory : IDesignTimeDbContextFactory<EasyChatzDbContext>
{
    /// <summary>Builds a context against a local design database. <paramref name="args"/> is ignored.</summary>
    /// <param name="args">Ignored.</param>
    /// <returns>The design-time context.</returns>
    public EasyChatzDbContext CreateDbContext(string[] args) =>
        new(EasyChatzDbContextFactory.BuildOptions(
            "Host=localhost;Database=easychatz_design;Username=postgres;Password=postgres"));
}
