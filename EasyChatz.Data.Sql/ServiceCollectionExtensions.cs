using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EasyChatz.Data.Sql;

/// <summary>Registers SQL Server as the EasyChatz database.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Stores EasyChatz rooms and messages in SQL Server. Tables use the <c>chatz</c> schema.
        /// A second call replaces the factory.
        /// </summary>
        /// <param name="connectionString">The SQL Server connection string.</param>
        /// <returns>The same service collection.</returns>
        /// <exception cref="ArgumentException"><paramref name="connectionString"/> is null or white space.</exception>
        public IServiceCollection AddEasyChatzSqlServer(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.RemoveAll<IEasyChatzDbContextFactory>();
            services.AddSingleton<IEasyChatzDbContextFactory>(new EasyChatzDbContextFactory(connectionString));

            return services;
        }
    }
}
