using Tahaqaq.Core.Reference.Models;
using Tahaqaq.Core.Reference.Services;
using Tahaqaq.Core.Shared.Constants;

namespace Tahaqaq.Api.Endpoints;

/// <summary>Public reference data: the lists every page needs, like the verdict scale.</summary>
public static class ReferenceEndpoints
{
    /// <summary>
    /// Adds <c>GET /api/v1/verdicts?locale=en</c>. Public on purpose: the verdict scale is published content.
    /// </summary>
    public static RouteGroupBuilder MapReferenceEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/verdicts", (VerdictListManager manager, string? locale, CancellationToken cancellationToken) =>
                manager.ListVerdictsAsync(locale ?? LocaleCodes.Default, cancellationToken))
            .AllowAnonymous()
            .WithName("ListVerdicts")
            .WithTags("Reference")
            .WithSummary("The 8-step verdict scale in one language (Arabic when the language is missing).")
            .Produces<IReadOnlyList<VerdictModel>>();
        return api;
    }
}
