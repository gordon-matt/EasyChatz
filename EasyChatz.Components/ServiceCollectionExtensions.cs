using EasyChatz.Components.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EasyChatz;

/// <summary>Points the chat components at an EasyChatz API.</summary>
public static class ComponentServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Points the chat UI at an EasyChatz API on another origin. Used by the WebAssembly custom element.
        /// Blazor Server and MVC should call <c>AddEasyChatz()</c> instead and use the services in-process.
        /// </summary>
        /// <param name="apiBaseUrl">The API root. A trailing slash is added when it is missing.</param>
        /// <param name="hubUrl">The hub address the browser connects to.</param>
        /// <param name="includeCredentials">Whether calls send the browser's cookies. The API must allow credentials. The default is <see langword="false"/>.</param>
        /// <param name="configureClient">Adds handlers, for example a bearer token. May be <see langword="null"/>.</param>
        /// <returns>The same service collection.</returns>
        public IServiceCollection AddEasyChatzHttpClient(
            string apiBaseUrl,
            string hubUrl,
            bool includeCredentials = false,
            Action<IHttpClientBuilder>? configureClient = null)
        {
            services.AddLocalize(isLibrary: true);
            string api = apiBaseUrl.TrimEnd('/') + "/";
            var builder = services.AddHttpClient<EasyChatzApiClient>(client => client.BaseAddress = new Uri(api, UriKind.Absolute));
            configureClient?.Invoke(builder);

            services.TryAddScoped<IChatService, HttpChatService>();
            services.TryAddScoped<IChatNotificationService, HttpChatNotificationService>();
            services.TryAddSingleton(new EasyChatzApiAddress(api, hubUrl, includeCredentials));
            return services;
        }
    }
}