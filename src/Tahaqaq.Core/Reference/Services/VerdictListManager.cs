using Microsoft.EntityFrameworkCore;
using Tahaqaq.Core.Reference.Converters;
using Tahaqaq.Core.Reference.Models;
using Tahaqaq.Data;

namespace Tahaqaq.Core.Reference.Services;

/// <summary>Reads the verdict scale for the public site and the admin screens.</summary>
public sealed class VerdictListManager(TahaqaqDbContext db)
{
    /// <summary>
    /// Returns the active verdicts in scale order, in the asked language.
    /// Example: asked in <c>ar</c>, the first item is "صحيح" (True).
    /// </summary>
    public async Task<IReadOnlyList<VerdictModel>> ListVerdictsAsync(string locale, CancellationToken cancellationToken)
    {
        var ratings = await db.VeracityRatings
            .AsNoTracking()
            .Where(rating => rating.IsActive)
            .OrderBy(rating => rating.Position)
            .ToListAsync(cancellationToken);

        return ratings.Select(rating => VerdictConverter.ToVerdictModel(rating, locale)).ToList();
    }
}
