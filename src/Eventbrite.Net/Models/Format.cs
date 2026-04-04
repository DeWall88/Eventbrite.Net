using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents an Eventbrite event format that describes the style of the event
/// (e.g. <c>"Conference"</c>, <c>"Concert"</c>, <c>"Festival"</c>).
/// </summary>
public record Format : EventbriteObject
{
    /// <summary>The canonical English name of the format.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The localized display name of the format for the current request locale.</summary>
    [JsonPropertyName("name_localized")]
    public string? NameLocalized { get; set; }

    /// <summary>A short canonical English name for the format.</summary>
    [JsonPropertyName("short_name")]
    public string? ShortName { get; set; }

    /// <summary>A short localized display name for the format.</summary>
    [JsonPropertyName("short_name_localized")]
    public string? ShortNameLocalized { get; set; }
}

/// <summary>
/// A paged list of <see cref="Format"/> objects returned by format list endpoints.
/// </summary>
public record FormatListResponse
{
    /// <summary>The formats returned on the current page.</summary>
    [JsonPropertyName("formats")]
    public Format[]? Formats { get; set; }

    /// <summary>Pagination metadata for retrieving additional pages.</summary>
    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; set; }
}
