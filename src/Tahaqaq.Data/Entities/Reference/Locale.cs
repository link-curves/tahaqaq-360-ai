namespace Tahaqaq.Data.Entities.Reference;

/// <summary>
/// One language the site publishes in. Example: code <c>AR</c>, labels
/// <c>{ "ar": "العربية", "en": "Arabic" }</c>.
/// </summary>
public sealed class Locale
{
    /// <summary>Upper-case language code, e.g. <c>AR</c> or <c>EN</c>.</summary>
    public required string Code { get; set; }

    /// <summary>The name of the language, in every language we have. Key = lower-case locale code.</summary>
    public required Dictionary<string, string> Labels { get; set; }

    /// <summary>Display order, smallest first.</summary>
    public int Position { get; set; }

    /// <summary>False hides the language without deleting it.</summary>
    public bool IsActive { get; set; } = true;
}
