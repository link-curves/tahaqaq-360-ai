using Tahaqaq.Core.Shared.Helpers;

namespace Tahaqaq.Core.Tests.Shared.Helpers;

/// <summary>
/// Proves the language fallback of ADR-0008: asked language, then Arabic, then any, then the code.
/// Uses the real labels of the FALSE verdict.
/// </summary>
[TestClass]
public sealed class LocalizedTextHelperTests
{
    private static readonly Dictionary<string, string> FalseVerdictLabels = new() { ["ar"] = "خاطئ", ["en"] = "False" };

    /// <summary>English asked, English present: English is returned.</summary>
    [TestMethod]
    public void Resolve_AskedLanguagePresent_ReturnsAskedLanguage()
    {
        Assert.AreEqual("False", LocalizedTextHelper.Resolve(FalseVerdictLabels, "en", "FALSE"));
    }

    /// <summary>The asked code is matched whatever its case: "EN" finds the "en" text.</summary>
    [TestMethod]
    public void Resolve_UpperCaseLocale_IsMatched()
    {
        Assert.AreEqual("False", LocalizedTextHelper.Resolve(FalseVerdictLabels, "EN", "FALSE"));
    }

    /// <summary>French asked but missing: falls back to Arabic, never to a blank.</summary>
    [TestMethod]
    public void Resolve_AskedLanguageMissing_FallsBackToArabic()
    {
        Assert.AreEqual("خاطئ", LocalizedTextHelper.Resolve(FalseVerdictLabels, "fr", "FALSE"));
    }

    /// <summary>No Arabic either: the first language present is used.</summary>
    [TestMethod]
    public void Resolve_NoArabic_FallsBackToAnyLanguage()
    {
        var englishOnly = new Dictionary<string, string> { ["en"] = "False" };
        Assert.AreEqual("False", LocalizedTextHelper.Resolve(englishOnly, "fr", "FALSE"));
    }

    /// <summary>An empty Arabic text counts as missing, so the next step is used.</summary>
    [TestMethod]
    public void Resolve_EmptyArabic_IsSkipped()
    {
        var emptyArabic = new Dictionary<string, string> { ["ar"] = "", ["en"] = "False" };
        Assert.AreEqual("False", LocalizedTextHelper.Resolve(emptyArabic, "fr", "FALSE"));
    }

    /// <summary>Nothing at all: the fallback (the code) is shown instead of a blank badge.</summary>
    [TestMethod]
    public void Resolve_NoText_ReturnsFallback()
    {
        Assert.AreEqual("FALSE", LocalizedTextHelper.Resolve(new Dictionary<string, string>(), "en", "FALSE"));
    }
}
