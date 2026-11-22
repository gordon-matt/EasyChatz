namespace EasyChatz.Data.Sql;

/// <summary>The SQL Server context. Tables live in the <c>chatz</c> schema.</summary>
public class EasyChatzDbContext(DbContextOptions<EasyChatzDbContext> options) : EasyChatzDbContextBase(options);
