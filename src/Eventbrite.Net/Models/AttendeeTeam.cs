using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A summary of the team an attendee belongs to within an Eventbrite event.
/// </summary>
public record AttendeeTeam
{
    /// <summary>The unique identifier of the team.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The display name of the team.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The UTC date and time when the attendee joined the team.</summary>
    [JsonPropertyName("date_joined")]
    public DateTime? DateJoined { get; set; }

    /// <summary>The unique identifier of the event this team belongs to.</summary>
    [JsonPropertyName("event_id")]
    public string? EventId { get; set; }
}
