using System.Security.Claims;
using Tahaqaq.Core.Account.Converters;
using Tahaqaq.Core.Account.Models;

namespace Tahaqaq.Api.Endpoints;

/// <summary>Endpoints about the logged-in caller.</summary>
public static class AccountEndpoints
{
    /// <summary>
    /// Adds <c>GET /api/v1/me</c>: who am I and which roles do I have. Needs a valid Keycloak ticket.
    /// </summary>
    public static RouteGroupBuilder MapAccountEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/me", (ClaimsPrincipal user) => CurrentUserConverter.ToCurrentUserModel(user))
            .WithName("GetCurrentUser")
            .WithTags("Account")
            .WithSummary("The logged-in caller and their Tahaqaq roles.")
            .Produces<CurrentUserModel>()
            .ProducesProblem(StatusCodes.Status401Unauthorized);
        return api;
    }
}
