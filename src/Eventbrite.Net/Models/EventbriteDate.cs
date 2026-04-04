using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents a point in time as returned by Eventbrite, expressed in three forms:
/// a UTC instant, a venue-local wall-clock time, and an IANA timezone name.
/// </summary>
public record EventbriteDate
{
    /// <summary>The IANA timezone identifier for the venue (e.g. <c>"America/New_York"</c>).</summary>
    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }

    /// <summary>The wall-clock date and time in the venue's local timezone.</summary>
    [JsonPropertyName("local")]
    public DateTime? Local { get; set; }

    /// <summary>The date and time expressed in UTC.</summary>
    [JsonPropertyName("utc")]
    public DateTime? Utc { get; set; }
}
