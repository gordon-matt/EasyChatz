namespace EasyChatz.Data.Npgsql;

/// <summary>The PostgreSQL context. Tables live in the <c>chatz</c> schema.</summary>
public class EasyChatzDbContext(DbContextOptions<EasyChatzDbContext> options) : EasyChatzDbContextBase(options);
