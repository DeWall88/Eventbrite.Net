using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Music-specific metadata for an event, capturing age restrictions,
/// sponsor attribution, and door-open time.
/// </summary>
public record MusicProperties
{
    /// <summary>
    /// The age restriction policy for the event
    /// (e.g. <c>18+</c>, <c>21+</c>, <c>all_ages</c>).
    /// </summary>
    [JsonPropertyName("age_restriction")]
    public string? AgeRestriction { get; set; }

    /// <summary>The name of the presenting sponsor or promoter for this event.</summary>
    [JsonPropertyName("presented_by")]
    public string? PresentedBy { get; set; }

    /// <summary>
    /// The time doors open to attendees, expressed as a time string
    /// relative to the event start (e.g. <c>30 minutes before</c>).
    /// </summary>
    [JsonPropertyName("door_time")]
    public string? DoorTime { get; set; }
}
