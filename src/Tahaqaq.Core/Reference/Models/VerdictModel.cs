namespace Tahaqaq.Core.Reference.Models;

/// <summary>
/// One verdict as the API sends it, already in one language.
/// Example: <c>{ "code": "FALSE", "label": "False", "description": "...", "position": 4 }</c>.
/// </summary>
public sealed record VerdictModel
{
    /// <summary>Stable code, e.g. <c>MOSTLY_TRUE</c>.</summary>
    public required string Code { get; init; }

    /// <summary>The badge text in the asked language.</summary>
    public required string Label { get; init; }

    /// <summary>The published meaning in the asked language; empty when not written yet.</summary>
    public required string Description { get; init; }

    /// <summary>Place on the scale, 0 = True.</summary>
    public required int Position { get; init; }
}
