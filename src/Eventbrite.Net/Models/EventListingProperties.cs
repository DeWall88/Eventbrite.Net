using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Supplementary listing properties for an event, providing quick flags
/// used to drive UI rendering without fetching full event details.
/// </summary>
public record EventListingProperties
{
    /// <summary>The URL of the seat map thumbnail image for this event's listing page.</summary>
    [JsonPropertyName("seatmap_thumbnail_url")]
    public string? SeatmapThumbnailUrl { get; set; }

    /// <summary>
    /// <see langword="true"/> if the event has at least one paid ticket class;
    /// <see langword="false"/> if all tickets are free.
    /// </summary>
    [JsonPropertyName("is_paid")]
    public bool? IsPaid { get; set; }
}
