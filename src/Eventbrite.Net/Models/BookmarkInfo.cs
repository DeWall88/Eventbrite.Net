using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Indicates whether the current user has bookmarked an event.
/// </summary>
public record BookmarkInfo
{
    /// <summary>
    /// <see langword="true"/> if the current user has bookmarked the associated event.
    /// </summary>
    [JsonPropertyName("bookmarked")]
    public bool? Bookmarked { get; set; }
}
