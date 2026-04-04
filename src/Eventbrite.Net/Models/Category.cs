using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents a top-level Eventbrite event category (e.g. <c>"Music"</c>, <c>"Sports"</c>).
/// </summary>
public record Category : EventbriteObject
{
    /// <summary>The canonical English name of the category.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The localized display name of the category for the current request locale.</summary>
    [JsonPropertyName("name_localized")]
    public string? NameLocalized { get; set; }

    /// <summary>A short canonical English name for the category.</summary>
    [JsonPropertyName("short_name")]
    public string? ShortName { get; set; }

    /// <summary>A short localized display name for the category.</summary>
    [JsonPropertyName("short_name_localized")]
    public string? ShortNameLocalized { get; set; }

    /// <summary>The subcategories belonging to this category.</summary>
    [JsonPropertyName("subcategories")]
    public Subcategory[]? Subcategories { get; set; }
}

/// <summary>
/// A paged list of <see cref="Category"/> objects returned by category list endpoints.
/// </summary>
public record CategoryListResponse
{
    /// <summary>The categories returned on the current page.</summary>
    [JsonPropertyName("categories")]
    public Category[]? Categories { get; set; }

    /// <summary>Pagination metadata for retrieving additional pages.</summary>
    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; set; }
}
