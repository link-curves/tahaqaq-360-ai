using Tahaqaq.Core.Reference.Models;
using Tahaqaq.Core.Shared.Helpers;
using Tahaqaq.Data.Entities.Reference;

namespace Tahaqaq.Core.Reference.Converters;

/// <summary>Turns a verdict row from the database into the one-language shape the API sends.</summary>
public static class VerdictConverter
{
    /// <summary>
    /// Example: the <c>FALSE</c> row asked in <c>en</c> becomes label "False".
    /// </summary>
    public static VerdictModel ToVerdictModel(VeracityRating rating, string locale) => new()
    {
        Code = rating.Code,
        Label = LocalizedTextHelper.Resolve(rating.Labels, locale, rating.Code),
        Description = LocalizedTextHelper.Resolve(rating.Descriptions, locale, string.Empty),
        Position = rating.Position,
    };
}
