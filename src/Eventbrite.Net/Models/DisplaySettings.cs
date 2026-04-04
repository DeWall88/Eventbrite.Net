using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Controls which date, time, location, and social fields are shown on the
/// event's public listing page.
/// </summary>
public record DisplaySettings
{
    /// <summary><see langword="true"/> if the event start date is shown on the listing page.</summary>
    [JsonPropertyName("show_start_date")]
    public bool? ShowStartDate { get; set; }

    /// <summary><see langword="true"/> if the event end date is shown on the listing page.</summary>
    [JsonPropertyName("show_end_date")]
    public bool? ShowEndDate { get; set; }

    /// <summary><see langword="true"/> if the start and end times are shown on the listing page.</summary>
    [JsonPropertyName("show_start_end_time")]
    public bool? ShowStartEndTime { get; set; }

    /// <summary><see langword="true"/> if the event timezone label is shown on the listing page.</summary>
    [JsonPropertyName("show_timezone")]
    public bool? ShowTimezone { get; set; }

    /// <summary><see langword="true"/> if a map of the venue location is shown on the listing page.</summary>
    [JsonPropertyName("show_map")]
    public bool? ShowMap { get; set; }

    /// <summary><see langword="true"/> if the remaining ticket count is shown to attendees.</summary>
    [JsonPropertyName("show_remaining")]
    public bool? ShowRemaining { get; set; }

    /// <summary><see langword="true"/> if the organizer's Facebook page link is shown on the listing page.</summary>
    [JsonPropertyName("show_organizer_facebook")]
    public bool? ShowOrganizerFacebook { get; set; }

    /// <summary><see langword="true"/> if the organizer's Twitter/X profile link is shown on the listing page.</summary>
    [JsonPropertyName("show_organizer_twitter")]
    public bool? ShowOrganizerTwitter { get; set; }

    /// <summary><see langword="true"/> if a count of Facebook friends attending is shown on the listing page.</summary>
    [JsonPropertyName("show_facebook_friends_going")]
    public bool? ShowFacebookFriendsGoing { get; set; }

    /// <summary>
    /// The attendee terminology used in the UI (e.g. <c>attendees</c> or <c>guests</c>).
    /// </summary>
    [JsonPropertyName("terminology")]
    public string? Terminology { get; set; }
}
