namespace Tahaqaq.Core.Shared.Constants;

/// <summary>
/// Names of the access rules endpoints can ask for.
/// Example: an admin endpoint says <c>.RequireAuthorization(AccessPolicies.Staff)</c>.
/// </summary>
public static class AccessPolicies
{
    /// <summary>Moderator, Admin or Super admin.</summary>
    public const string Staff = "staff";

    /// <summary>Admin or Super admin.</summary>
    public const string Admins = "admins";
}
