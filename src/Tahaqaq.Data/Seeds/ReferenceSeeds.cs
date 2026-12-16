using Tahaqaq.Data.Entities.Reference;

namespace Tahaqaq.Data.Seeds;

/// <summary>
/// The fixed starting rows of the reference tables, written into the first migration.
/// Copied from the old platform's <c>lookups.ts</c> so codes, labels and order do not change.
/// Example: the verdict <c>HALF_TRUE</c> is "صحيح جزئياً" in Arabic and "Half True" in English.
/// </summary>
public static class ReferenceSeeds
{
    /// <summary>Arabic first (the default language), then English.</summary>
    public static IReadOnlyList<Locale> Locales { get; } =
    [
        new() { Code = "AR", Position = 0, Labels = new() { ["ar"] = "العربية", ["en"] = "Arabic" } },
        new() { Code = "EN", Position = 1, Labels = new() { ["ar"] = "الإنجليزية", ["en"] = "English" } },
    ];

    /// <summary>
    /// The 8 verdicts, in the order of the published scale.
    /// The descriptions are placeholders: the client writes the final wording (it is their public promise).
    /// </summary>
    public static IReadOnlyList<VeracityRating> Verdicts { get; } =
    [
        new()
        {
            Code = "TRUE", Position = 0,
            Labels = new() { ["ar"] = "صحيح", ["en"] = "True" },
            Descriptions = new() { ["ar"] = "الادعاء دقيق ومدعوم بالأدلة المتاحة.", ["en"] = "The claim is accurate and supported by the available evidence." },
        },
        new()
        {
            Code = "MOSTLY_TRUE", Position = 1,
            Labels = new() { ["ar"] = "صحيح في معظمه", ["en"] = "Mostly True" },
            Descriptions = new() { ["ar"] = "الادعاء دقيق في جوهره مع حاجة إلى توضيح أو تفصيل إضافي.", ["en"] = "The claim is accurate in substance but needs clarification or additional context." },
        },
        new()
        {
            Code = "HALF_TRUE", Position = 2,
            Labels = new() { ["ar"] = "صحيح جزئياً", ["en"] = "Half True" },
            Descriptions = new() { ["ar"] = "الادعاء يتضمن عناصر صحيحة وأخرى غير دقيقة.", ["en"] = "The claim contains both accurate and inaccurate elements." },
        },
        new()
        {
            Code = "MOSTLY_FALSE", Position = 3,
            Labels = new() { ["ar"] = "خاطئ في معظمه", ["en"] = "Mostly False" },
            Descriptions = new() { ["ar"] = "الادعاء يحتوي على عنصر من الحقيقة لكنه مضلل في جوهره.", ["en"] = "The claim contains an element of truth but is misleading in substance." },
        },
        new()
        {
            Code = "FALSE", Position = 4,
            Labels = new() { ["ar"] = "خاطئ", ["en"] = "False" },
            Descriptions = new() { ["ar"] = "الادعاء غير دقيق وتناقضه الأدلة المتاحة.", ["en"] = "The claim is inaccurate and contradicted by the available evidence." },
        },
        new()
        {
            Code = "MISLEADING", Position = 5,
            Labels = new() { ["ar"] = "مضلل", ["en"] = "Misleading" },
            Descriptions = new() { ["ar"] = "المعلومات صحيحة في ظاهرها لكنها مقدَّمة بطريقة تقود إلى استنتاج خاطئ.", ["en"] = "The information is technically accurate but framed so as to lead to a false conclusion." },
        },
        new()
        {
            Code = "SATIRE", Position = 6,
            Labels = new() { ["ar"] = "سخرية", ["en"] = "Satire" },
            Descriptions = new() { ["ar"] = "المحتوى ساخر في أصله وليس المقصود منه أن يُفهم على أنه خبر.", ["en"] = "The content originated as satire and was not intended to be read as news." },
        },
        new()
        {
            Code = "UNVERIFIABLE", Position = 7,
            Labels = new() { ["ar"] = "غير قابل للتحقق", ["en"] = "Unverifiable" },
            Descriptions = new() { ["ar"] = "لا تتوفر أدلة كافية لتأكيد الادعاء أو نفيه.", ["en"] = "There is insufficient evidence available to confirm or refute the claim." },
        },
    ];
}
