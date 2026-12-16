namespace Tahaqaq.Data.Entities.Reference;

/// <summary>
/// One step of the published verdict scale. Example: code <c>MOSTLY_FALSE</c>,
/// label <c>{ "ar": "خاطئ في معظمه", "en": "Mostly False" }</c>.
/// The 8 steps are the product's public promise: never merge, drop or reorder them
/// without a product decision.
/// </summary>
public sealed class VeracityRating
{
    /// <summary>Stable code used everywhere in the code and the API, e.g. <c>FALSE</c>.</summary>
    public required string Code { get; set; }

    /// <summary>The short name shown on a verdict badge, per language.</summary>
    public required Dictionary<string, string> Labels { get; set; }

    /// <summary>The published meaning of the verdict, per language. Empty when none is written yet. Placeholder text until the client writes it.</summary>
    public Dictionary<string, string> Descriptions { get; set; } = [];

    /// <summary>Display order on the scale, smallest first.</summary>
    public int Position { get; set; }

    /// <summary>False hides the verdict from new fact-checks without deleting it.</summary>
    public bool IsActive { get; set; } = true;
}
