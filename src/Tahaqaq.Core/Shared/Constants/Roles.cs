namespace Tahaqaq.Core.Shared.Constants;

/// <summary>
/// The role names exactly as Keycloak writes them in the login ticket.
/// Order of power: User, then Moderator, then Admin, then Super admin.
/// </summary>
public static class Roles
{
    /// <summary>Any registered reader.</summary>
    public const string User = "user";

    /// <summary>Reviews submissions and drafts.</summary>
    public const string Moderator = "moderator";

    /// <summary>Publishes and manages content.</summary>
    public const string Admin = "admin";

    /// <summary>Manages staff and settings.</summary>
    public const string SuperAdmin = "super_admin";
}
