using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents the organizer profile associated with an Eventbrite event,
/// including branding, social links, and event history counts.
/// </summary>
public record Organizer : EventbriteObject
{
    /// <summary>The display name of the organizer.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>A short description of the organizer in plain-text and HTML.</summary>
    [JsonPropertyName("description")]
    public MultipartText? Description { get; set; }

    /// <summary>A long-form description of the organizer in plain-text and HTML.</summary>
    [JsonPropertyName("long_description")]
    public MultipartText? LongDescription { get; set; }

    /// <summary>The Eventbrite media identifier for the organizer's logo image.</summary>
    [JsonPropertyName("logo_id")]
    public string? LogoId { get; set; }

    /// <summary>The organizer's logo image; populated when the <c>logo</c> expansion is requested.</summary>
    [JsonPropertyName("logo")]
    public Image? Logo { get; set; }

    /// <summary>The public Eventbrite profile URL for this organizer.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>The total number of past events run by this organizer.</summary>
    [JsonPropertyName("num_past_events")]
    public int? NumPastEvents { get; set; }

    /// <summary>The total number of upcoming future events run by this organizer.</summary>
    [JsonPropertyName("num_future_events")]
    public int? NumFutureEvents { get; set; }

    /// <summary>The organizer's Twitter handle, or <see langword="null"/> if not set.</summary>
    [JsonPropertyName("twitter")]
    public string? Twitter { get; set; }

    /// <summary>The organizer's Facebook page URL or identifier, or <see langword="null"/> if not set.</summary>
    [JsonPropertyName("facebook")]
    public string? Facebook { get; set; }
}
