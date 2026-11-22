using Microsoft.Extensions.Hosting;

namespace EasyChatz.Services.Hosting;

/// <summary>
/// Applies EasyChatz migrations at startup and seeds the single-tenant Announcements room.
/// A missing database or a failed migration is logged, and the host still starts. Seeding is skipped after a failed migration.
/// </summary>
internal sealed class EasyChatzDatabaseInitializer(
    ILogger<EasyChatzDatabaseInitializer> logger,
    IOptions<EasyChatzOptions> options,
    IServiceProvider services) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var contextFactory = services.GetService<IEasyChatzDbContextFactory>();
        if (contextFactory is null)
        {
            logger.LogWarning("EasyChatz has no database, so chat will not be stored.");
            return;
        }

        if (options.Value.AutoMigrate)
        {
            try
            {
                using var context = contextFactory.GetContext();
                await context.Database.MigrateAsync(cancellationToken);
                logger.LogInformation("EasyChatz database is up to date ({Provider})", contextFactory.ProviderName);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Logged rather than thrown so a database outage doesn't take the host's own pages down with it.
                logger.LogError(ex, "Could not migrate the EasyChatz database ({Provider})", contextFactory.ProviderName);
                return;
            }
        }

        if (!options.Value.AllowRooms)
        {
            return;
        }

        var rooms = services.GetRequiredService<IRepository<ChatRoom>>();
        try
        {
            string name = options.Value.AnnouncementsRoomName;
            bool exists = await rooms.ExistsAsync(
                r => r.TenantId == string.Empty && r.Name == name,
                ContextOptions.ForCancellationToken(cancellationToken));

            if (!exists)
            {
                await rooms.InsertAsync(new ChatRoom
                {
                    TenantId = string.Empty,
                    Name = name,
                    AdminUserId = Constants.SystemUserId,
                    CreatedAtUtc = DateTime.UtcNow,
                }, ContextOptions.ForCancellationToken(cancellationToken));

                logger.LogInformation("Created the {Room} room", name);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Could not seed the EasyChatz Announcements room");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
