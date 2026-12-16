namespace Tahaqaq.Core.Account.Models;

/// <summary>
/// Who is calling, as read from their Keycloak ticket.
/// Example: <c>{ "id": "5f1c...", "name": "Ali", "email": "ali@...", "roles": ["admin"] }</c>.
/// </summary>
public sealed record CurrentUserModel
{
    /// <summary>The Keycloak user id (the ticket's <c>sub</c>).</summary>
    public required string Id { get; init; }

    /// <summary>Display name, or the email when no name is set.</summary>
    public required string Name { get; init; }

    /// <summary>Email address; empty when Keycloak has none.</summary>
    public required string Email { get; init; }

    /// <summary>Tahaqaq roles the user holds, e.g. <c>moderator</c>.</summary>
    public required IReadOnlyList<string> Roles { get; init; }
}
