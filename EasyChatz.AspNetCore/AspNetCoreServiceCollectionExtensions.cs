using Microsoft.Extensions.Options;

namespace EasyChatz;

/// <summary>Registers EasyChatz for an ASP.NET Core host, including SignalR.</summary>
public static class AspNetCoreServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers EasyChatz, including the SignalR backplane used to push messages.
        /// Choose a database as well, for example <c>AddEasyChatzSqlite()</c>. Register
        /// <see cref="IChatUserDirectory"/> before this so names come from the host's accounts.
        /// A directory or tenant registered first is left in place.
        /// The current user and the realtime publisher are the HTTP and SignalR implementations.
        /// </summary>
        /// <param name="configure">Optional changes applied after the configuration section is bound.</param>
        /// <returns>The same service collection.</returns>
        public IServiceCollection AddEasyChatz(Action<EasyChatzOptions>? configure = null)
        {
            services.AddEasyChatzServices(configure);
            services.AddProblemDetails();
            services.AddSignalR();
            services.AddHttpContextAccessor();

            services.Replace(ServiceDescriptor.Scoped<IChatCurrentUser, ChatCurrentUser>());
            services.Replace(ServiceDescriptor.Scoped<IChatRealtime, SignalRChatRealtime>());

            services.TryAddSingleton(provider =>
            {
                var options = provider.GetRequiredService<IOptions<EasyChatzOptions>>().Value;
                return EasyChatzApiAddress.Relative(options.ApiPrefix, options.HubPath);
            });

            return services;
        }
    }
}
