using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A single content block within a <see cref="StructuredContentPage"/>, describing
/// its layout, type, and the rich-text or media payload it carries.
/// </summary>
public record StructuredContentModule
{
    /// <summary>The unique identifier of this content module.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The module type that determines how its content is rendered
    /// (e.g. <c>text</c>, <c>image</c>, <c>video</c>).
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>
    /// The layout variant applied to this module
    /// (e.g. <c>full_width</c>, <c>centered</c>).
    /// </summary>
    [JsonPropertyName("layout")]
    public string? Layout { get; set; }

    /// <summary>Optional schedule controlling when this module is visible to attendees.</summary>
    [JsonPropertyName("timed_display")]
    public TimedDisplay? TimedDisplay { get; set; }

    /// <summary>Hypermedia links for actions available on this module.</summary>
    [JsonPropertyName("resource_uris")]
    public ResourceUris? ResourceUris { get; set; }

    /// <summary>
    /// The semantic role of this module within the page
    /// (e.g. <c>summary</c>, <c>agenda</c>).
    /// </summary>
    [JsonPropertyName("semantic_purpose")]
    public string? SemanticPurpose { get; set; }

    /// <summary>The rich-text body of this module in both HTML and plain-text forms.</summary>
    [JsonPropertyName("data")]
    public MultipartText? Data { get; set; }

    /// <summary>An image attached to this module, if the module type is image-based.</summary>
    [JsonPropertyName("image")]
    public Image? Image { get; set; }

    /// <summary>A URL associated with this module (e.g. a video link or call-to-action target).</summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }
}
