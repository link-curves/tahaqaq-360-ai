using System.Security.Claims;
using Tahaqaq.Core.Account.Models;
using Tahaqaq.Core.Shared.Constants;

namespace Tahaqaq.Core.Account.Converters;

/// <summary>Reads the caller's identity out of a checked Keycloak ticket.</summary>
public static class CurrentUserConverter
{
    /// <summary>Only these role names are ours; Keycloak's built-in ones (e.g. <c>offline_access</c>) are left out.</summary>
    private static readonly HashSet<string> TahaqaqRoles = [Roles.User, Roles.Moderator, Roles.Admin, Roles.SuperAdmin];

    /// <summary>
    /// Example: a ticket with <c>sub=42</c>, <c>name=Ali</c> and roles <c>admin, offline_access</c>
    /// becomes Id "42", Name "Ali", Roles ["admin"].
    /// </summary>
    public static CurrentUserModel ToCurrentUserModel(ClaimsPrincipal user)
    {
        var email = user.FindFirst("email")?.Value ?? string.Empty;
        return new CurrentUserModel
        {
            Id = user.FindFirst("sub")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty,
            Name = user.FindFirst("name")?.Value ?? user.FindFirst("preferred_username")?.Value ?? email,
            Email = email,
            Roles = user.FindAll("roles").Select(claim => claim.Value).Where(TahaqaqRoles.Contains).Order().ToList(),
        };
    }
}
