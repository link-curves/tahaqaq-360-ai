using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Tahaqaq.Data.Converters;

/// <summary>
/// Stores a "text in every language" dictionary as one JSON column.
/// Example: <c>{ "ar": "صحيح", "en": "True" }</c> is saved as that exact JSON.
/// Adding French later is adding a key, not a column (ADR-0008).
/// </summary>
public sealed class LocalizedTextJsonConverter() : ValueConverter<Dictionary<string, string>, string>(
    labels => JsonSerializer.Serialize(labels, JsonSerializerOptions.Default),
    json => JsonSerializer.Deserialize<Dictionary<string, string>>(json, JsonSerializerOptions.Default) ?? new Dictionary<string, string>());

/// <summary>
/// Tells EF Core how to spot a change inside a localized-text dictionary, so editing
/// one label (e.g. only the English one) is saved.
/// </summary>
public sealed class LocalizedTextComparer() : ValueComparer<Dictionary<string, string>>(
    (left, right) => JsonSerializer.Serialize(left, JsonSerializerOptions.Default) == JsonSerializer.Serialize(right, JsonSerializerOptions.Default),
    labels => JsonSerializer.Serialize(labels, JsonSerializerOptions.Default).GetHashCode(),
    labels => new Dictionary<string, string>(labels));
