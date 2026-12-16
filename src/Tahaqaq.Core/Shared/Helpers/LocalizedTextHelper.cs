using Tahaqaq.Core.Shared.Constants;

namespace Tahaqaq.Core.Shared.Helpers;

/// <summary>
/// Picks one language out of a "text in every language" dictionary (ADR-0008).
/// </summary>
public static class LocalizedTextHelper
{
    /// <summary>
    /// Returns the text in the asked language, falling back step by step so a page never shows a blank.
    /// Order: asked language, then Arabic, then any language present, then the fallback text.
    /// Example: labels <c>{ "ar": "خاطئ", "en": "False" }</c> asked in <c>fr</c> gives "خاطئ".
    /// </summary>
    /// <param name="texts">Text per language, keyed by lower-case code.</param>
    /// <param name="locale">The asked language, any case (e.g. "EN" or "en").</param>
    /// <param name="fallback">Used when the dictionary is empty, usually the code itself.</param>
    public static string Resolve(IReadOnlyDictionary<string, string> texts, string locale, string fallback)
    {
        var asked = locale.Trim().ToLowerInvariant();
        if (texts.TryGetValue(asked, out var inAskedLanguage) && inAskedLanguage.Length > 0)
        {
            return inAskedLanguage;
        }

        if (texts.TryGetValue(LocaleCodes.Default, out var inDefaultLanguage) && inDefaultLanguage.Length > 0)
        {
            return inDefaultLanguage;
        }

        return texts.Values.FirstOrDefault(text => text.Length > 0) ?? fallback;
    }
}
