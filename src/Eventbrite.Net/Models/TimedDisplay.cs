using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Defines an absolute or event-relative time window that controls when a
/// structured-content module or widget is visible to attendees.
/// </summary>
public record TimedDisplay
{
    /// <summary>The UTC date and time at which visibility begins (absolute schedule).</summary>
    [JsonPropertyName("absolute_start_utc")]
    public DateTime? AbsoluteStartUtc { get; set; }

    /// <summary>The UTC date and time at which visibility ends (absolute schedule).</summary>
    [JsonPropertyName("absolute_end_utc")]
    public DateTime? AbsoluteEndUtc { get; set; }

    /// <summary>
    /// The event-relative start offset expressed as an ISO 8601 duration string
    /// (e.g. <c>-P1D</c> for one day before the event).
    /// </summary>
    [JsonPropertyName("relative_start")]
    public string? RelativeStart { get; set; }

    /// <summary>
    /// The event-relative end offset expressed as an ISO 8601 duration string
    /// (e.g. <c>PT2H</c> for two hours after the event starts).
    /// </summary>
    [JsonPropertyName("relative_end")]
    public string? RelativeEnd { get; set; }
}
