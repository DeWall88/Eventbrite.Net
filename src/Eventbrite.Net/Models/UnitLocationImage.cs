using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents an image pinned to a specific pixel position within a unit
/// location layout (e.g. on a venue floor plan or seat map).
/// </summary>
public record UnitLocationImage
{
    /// <summary>The publicly accessible URL of this location image.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>The horizontal pixel offset of this image within the location layout.</summary>
    [JsonPropertyName("x")]
    public int? X { get; set; }

    /// <summary>The vertical pixel offset of this image within the location layout.</summary>
    [JsonPropertyName("y")]
    public int? Y { get; set; }
}
