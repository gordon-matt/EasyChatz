using Microsoft.EntityFrameworkCore.Design;

namespace EasyChatz.Data.Sqlite;

/// <summary>Used by <c>dotnet ef</c> so migrations can be generated without a host application.</summary>
public class EasyChatzDbContextDesignTimeFactory : IDesignTimeDbContextFactory<EasyChatzDbContext>
{
    /// <summary>Builds a context against a local design file. <paramref name="args"/> is ignored.</summary>
    /// <param name="args">Ignored.</param>
    /// <returns>The design-time context.</returns>
    public EasyChatzDbContext CreateDbContext(string[] args) =>
        new(EasyChatzDbContextFactory.BuildOptions("Data Source=easychatz_design.db"));
}
