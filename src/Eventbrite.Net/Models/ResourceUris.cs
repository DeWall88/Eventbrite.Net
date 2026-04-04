using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A set of hypermedia action URIs returned alongside a structured-content
/// resource, providing pre-built URLs for common operations such as adding
/// modules, previewing, publishing, and self-referencing.
/// </summary>
public record ResourceUris
{
    /// <summary>The URI for adding a new content module to the associated resource.</summary>
    [JsonPropertyName("add_module")]
    public string? AddModule { get; set; }

    /// <summary>The URI for previewing a content module in the associated resource.</summary>
    [JsonPropertyName("preview_module")]
    public string? PreviewModule { get; set; }

    /// <summary>The URI for publishing the associated resource.</summary>
    [JsonPropertyName("publish")]
    public string? Publish { get; set; }

    /// <summary>The canonical URI of the associated resource itself.</summary>
    [JsonPropertyName("self")]
    public string? Self { get; set; }
}
