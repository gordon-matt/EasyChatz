namespace EasyChatz;

/// <summary>
/// Where the browser reaches the API and the SignalR hub. Server hosts use relative paths;
/// the WebAssembly custom element uses absolute ones.
/// </summary>
public sealed class EasyChatzApiAddress
{
    /// <summary>Stores where the browser reaches the API and the hub.</summary>
    /// <param name="apiBaseUrl">The API root. A trailing slash is added when it is missing.</param>
    /// <param name="hubUrl">The hub address the browser connects to.</param>
    /// <param name="includeCredentials">Whether JSON and hub calls send the browser's cookies. The default is <see langword="false"/>.</param>
    public EasyChatzApiAddress(string apiBaseUrl, string hubUrl, bool includeCredentials = false)
    {
        ApiBaseUrl = apiBaseUrl.EndsWith('/') ? apiBaseUrl : apiBaseUrl + "/";
        HubUrl = hubUrl;
        IncludeCredentials = includeCredentials;
    }

    /// <summary>The API root, always with a trailing slash.</summary>
    public string ApiBaseUrl { get; }

    /// <summary>The hub address the browser connects to.</summary>
    public string HubUrl { get; }

    /// <summary>Send the browser's cookies on cross-origin calls. The API must allow credentials.</summary>
    public bool IncludeCredentials { get; }

    /// <summary>An address for a server host. Cookies are included, because the page and the API share an origin.</summary>
    /// <param name="apiPrefix">The API prefix, with or without slashes.</param>
    /// <param name="hubPath">The hub path, with or without a leading slash.</param>
    /// <returns>A relative API root and a root-absolute hub path.</returns>
    public static EasyChatzApiAddress Relative(string apiPrefix, string hubPath) =>
        new(apiPrefix.Trim('/') + "/", "/" + hubPath.Trim('/'), includeCredentials: true);
}
