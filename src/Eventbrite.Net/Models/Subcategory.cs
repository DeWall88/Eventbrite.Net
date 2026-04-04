using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents an Eventbrite event subcategory that belongs to a parent <see cref="Category"/>
/// (e.g. <c>"Rock"</c> under <c>"Music"</c>).
/// </summary>
public record Subcategory : EventbriteObject
{
    /// <summary>The display name of the subcategory.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The parent category this subcategory belongs to.</summary>
    [JsonPropertyName("parent_category")]
    public Category? ParentCategory { get; set; }
}
