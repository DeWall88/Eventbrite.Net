using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents a team of attendees registered together for an event,
/// identified by a shared token and tracked with a membership count.
/// </summary>
public record EventTeam
{
    /// <summary>The unique identifier of this team.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The display name of this team.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The unique identifier of the attendee who created this team.</summary>
    [JsonPropertyName("creator")]
    public string? Creator { get; set; }

    /// <summary>The UTC date and time when this team was last modified.</summary>
    [JsonPropertyName("changed")]
    public DateTime? Changed { get; set; }

    /// <summary>The UTC date and time when this team was created.</summary>
    [JsonPropertyName("created")]
    public DateTime? Created { get; set; }

    /// <summary>The number of attendees who have joined this team.</summary>
    [JsonPropertyName("attendee_count")]
    public int? AttendeeCount { get; set; }

    /// <summary>
    /// The shareable token other attendees can use to join this team during registration.
    /// </summary>
    [JsonPropertyName("token")]
    public string? Token { get; set; }

    /// <summary>The unique identifier of the event this team belongs to.</summary>
    [JsonPropertyName("event_id")]
    public string? EventId { get; set; }

    /// <summary>The UTC date and time when the current attendee joined this team.</summary>
    [JsonPropertyName("date_joined")]
    public DateTime? DateJoined { get; set; }
}

/// <summary>
/// A paged list of <see cref="EventTeam"/> objects returned by the Eventbrite API.
/// </summary>
public record TeamListResponse
{
    /// <summary>The teams on the current page.</summary>
    [JsonPropertyName("teams")]
    public EventTeam[]? Teams { get; set; }

    /// <summary>Pagination metadata for retrieving additional pages.</summary>
    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; set; }
}
