using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A text value represented in both plain-text and HTML forms,
/// as returned by Eventbrite for rich-text fields such as event descriptions.
/// </summary>
public record MultipartText
{
    /// <summary>The plain-text representation of the content.</summary>
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    /// <summary>The HTML representation of the content.</summary>
    [JsonPropertyName("html")]
    public string? Html { get; set; }
}