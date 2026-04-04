using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A lightweight UI widget embedded on a <see cref="StructuredContentPage"/>,
/// identified by type with an associated data payload.
/// </summary>
public record StructuredContentWidget
{
    /// <summary>
    /// The widget type that determines how it is rendered
    /// (e.g. <c>countdown</c>, <c>social_share</c>).
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>
    /// The serialized configuration or content data for this widget.
    /// </summary>
    [JsonPropertyName("data")]
    public string? Data { get; set; }
}
