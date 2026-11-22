using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EasyChatz.Data.MySql;

/// <summary>Registers MySQL as the EasyChatz database.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Stores EasyChatz rooms and messages in MySQL. Tables are prefixed with <c>EasyChatz_</c>,
        /// because a schema is a database. A second call replaces the factory.
        /// </summary>
        /// <param name="connectionString">The MySQL connection string.</param>
        /// <returns>The same service collection.</returns>
        /// <exception cref="ArgumentException"><paramref name="connectionString"/> is null or white space.</exception>
        public IServiceCollection AddEasyChatzMySql(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.RemoveAll<IEasyChatzDbContextFactory>();
            services.AddSingleton<IEasyChatzDbContextFactory>(new EasyChatzDbContextFactory(connectionString));

            return services;
        }
    }
}
