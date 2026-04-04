using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents the seat map associated with an event venue, including its
/// capacity and a thumbnail preview image.
/// </summary>
public record SeatMap
{
    /// <summary>The display name of this seat map.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The unique identifier of the event this seat map is associated with.</summary>
    [JsonPropertyName("event_id")]
    public string? EventId { get; set; }

    /// <summary>The unique identifier of the venue this seat map belongs to.</summary>
    [JsonPropertyName("venue_id")]
    public string? VenueId { get; set; }

    /// <summary>The total seating capacity defined by this seat map.</summary>
    [JsonPropertyName("capacity")]
    public int? Capacity { get; set; }

    /// <summary>The URL of the thumbnail image preview for this seat map.</summary>
    [JsonPropertyName("thumbnail_url")]
    public string? ThumbnailUrl { get; set; }
}
