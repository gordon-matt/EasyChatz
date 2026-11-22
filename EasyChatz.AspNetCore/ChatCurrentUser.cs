using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace EasyChatz;

/// <summary>Reads the signed-in user from the HTTP request, or from the Blazor circuit when there is no request.</summary>
public sealed class ChatCurrentUser(
    IHttpContextAccessor httpContextAccessor,
    IServiceProvider services,
    IChatUserDirectory directory) : IChatCurrentUser
{
    /// <summary>
    /// The signed-in person. The id is the name-identifier claim.
    /// They are an administrator when the directory says so, when they are in the Administrator role, or when the <c>ec-admin</c> claim is <c>true</c>.
    /// They can create rooms when they are an administrator, when the directory allows it, when the <c>ec-rooms</c> claim is <c>true</c>, or when the directory has no such person.
    /// A Blazor circuit is used when the HTTP request has no signed-in user.
    /// </summary>
    /// <param name="cancellationToken">Cancels the directory lookup.</param>
    /// <returns>The person, or <see langword="null"/> when nobody is signed in or the name identifier is missing.</returns>
    public async Task<ChatUser?> GetAsync(CancellationToken cancellationToken = default)
    {
        ClaimsPrincipal? principal = httpContextAccessor.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true)
        {
            principal = await FromCircuitAsync();
        }

        if (principal?.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        string? id = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(id))
        {
            return null;
        }

        var person = await directory.FindAsync(id, cancellationToken);
        bool administrator = person?.IsAdministrator == true
            || principal.IsInRole("Administrator")
            || principal.HasClaim("ec-admin", "true");
        bool canCreateRooms = administrator || person?.CanCreateRooms == true || principal.HasClaim("ec-rooms", "true");
        string displayName = person?.DisplayName
            ?? principal.Identity?.Name
            ?? id;

        return new ChatUser(id, displayName, administrator, canCreateRooms || person is null);
    }

    private async Task<ClaimsPrincipal?> FromCircuitAsync()
    {
        var authentication = services.GetService<AuthenticationStateProvider>();
        if (authentication is null)
        {
            return null;
        }

        try
        {
            return (await authentication.GetAuthenticationStateAsync()).User;
        }
        catch (InvalidOperationException)
        {
            // No circuit, for example a background task. The HTTP principal is the other path.
            return null;
        }
    }
}
