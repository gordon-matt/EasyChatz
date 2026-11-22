using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EasyChatz.Data.Sqlite;

/// <summary>Registers SQLite as the EasyChatz database.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Stores EasyChatz rooms and messages in SQLite. Tables are prefixed with <c>EasyChatz_</c>.
        /// Foreign keys are turned on, and the database folder is created when it is missing.
        /// A second call replaces the factory.
        /// </summary>
        /// <param name="connectionString">
        /// A SQLite connection string. When omitted, data goes to <c>EasyChatz.db</c> under the
        /// user's local application data folder, which survives redeployments of the app's own folder.
        /// The folder name is the entry assembly's name, or EasyChatz when there is none.
        /// </param>
        /// <returns>The same service collection.</returns>
        public IServiceCollection AddEasyChatzSqlite(string? connectionString = null)
        {
            string resolved = string.IsNullOrWhiteSpace(connectionString)
                ? $"Data Source={DefaultDatabasePath()}"
                : connectionString;

            services.RemoveAll<IEasyChatzDbContextFactory>();
            services.AddSingleton<IEasyChatzDbContextFactory>(new EasyChatzDbContextFactory(resolved));

            return services;
        }
    }

    private static string DefaultDatabasePath()
    {
        string appName = Assembly.GetEntryAssembly()?.GetName().Name ?? "EasyChatz";

        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            appName,
            "EasyChatz.db");
    }
}
