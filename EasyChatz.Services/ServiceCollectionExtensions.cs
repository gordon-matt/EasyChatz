using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EasyChatz.Services;

/// <summary>Registers the chat services. A database registration is separate.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers EasyChatz services and Extenso repositories bound to <see cref="IEasyChatzDbContextFactory"/>.
        /// Add a database as well, for example <c>AddEasyChatzSqlite()</c>, and register
        /// <see cref="IChatUserDirectory"/> first so display names come from the host.
        /// A directory, tenant, current user, or realtime publisher registered first is left in place.
        /// Calling this again does not add a second copy of those services. Repositories are replaced.
        /// No database registration logs a warning and the host still starts. A failed migration is logged and does not stop the host, and the Announcements room is not seeded.
        /// Turning automatic migration off skips that step. The empty-tenant Announcements room is seeded when rooms are on.
        /// Language packs are registered with <c>AddLocalize(isLibrary: true)</c>. A host that calls <c>AddLocalize()</c> replaces the localizer and can override keys that start with <c>EasyChatz/</c>.
        /// </summary>
        /// <param name="configure">Optional changes applied after the configuration section is bound.</param>
        /// <returns>The same service collection.</returns>
        public IServiceCollection AddEasyChatzServices(Action<EasyChatzOptions>? configure = null)
        {
            services.AddLocalize(isLibrary: true);
            var optionsBuilder = services.AddOptions<EasyChatzOptions>().BindConfiguration(EasyChatzOptions.SectionName);
            if (configure is not null)
            {
                optionsBuilder.Configure(configure);
            }

            services.AddEasyChatzRepository<ChatRoom>();
            services.AddEasyChatzRepository<ChatMessage>();
            services.AddEasyChatzRepository<MessageNotification>();
            services.AddEasyChatzRepository<ChatUserBlock>();
            services.AddEasyChatzRepository<ChatConnection>();

            services.TryAddSingleton<IChatRealtime, NullChatRealtime>();
            services.TryAddScoped<IChatTenant, DefaultChatTenant>();
            services.TryAddScoped<IChatUserDirectory, FallbackChatUserDirectory>();
            services.TryAddScoped<IChatCurrentUser, UnauthenticatedChatUser>();
            services.TryAddScoped<IChatService, ChatService>();
            services.TryAddScoped<ChatNotificationService>();
            services.TryAddScoped<IChatNotificationService>(sp => sp.GetRequiredService<ChatNotificationService>());
            services.TryAddScoped<IChatDeliveryQueue>(sp => sp.GetRequiredService<ChatNotificationService>());

            services.AddHostedService<Hosting.EasyChatzDatabaseInitializer>();
            return services;
        }

        private void AddEasyChatzRepository<TEntity>()
            where TEntity : class, IEntity =>
            // Replace, so a host that calls AddEntityFrameworkRepository() for its own context
            // does not leave EasyChatz reading the wrong database.
            services.Replace(ServiceDescriptor.Singleton<IRepository<TEntity>>(
                sp => new EntityFrameworkRepository<TEntity>(sp.GetRequiredService<IEasyChatzDbContextFactory>())));
    }
}