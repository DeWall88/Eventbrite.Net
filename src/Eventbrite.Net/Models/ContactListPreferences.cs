using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// An attendee's marketing contact list opt-in preferences captured during registration.
/// </summary>
public record ContactListPreferences
{
    /// <summary><see langword="true"/> if the organizer has a contact list configured for this event.</summary>
    [JsonPropertyName("has_contact_list")]
    public bool? HasContactList { get; set; }

    /// <summary><see langword="true"/> if the attendee has opted in to the organizer's contact list.</summary>
    [JsonPropertyName("has_opted_in")]
    public bool? HasOptedIn { get; set; }

    /// <summary>The Eventbrite resource type discriminator for this object.</summary>
    [JsonPropertyName("_type")]
    public string? Type { get; set; }
}
