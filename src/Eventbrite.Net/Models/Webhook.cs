using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents an Eventbrite webhook subscription that delivers event-driven
/// notifications to a registered endpoint URL.
/// </summary>
public record Webhook : EventbriteObject
{
    /// <summary>The URL that receives POST notifications when the subscribed actions occur.</summary>
    [JsonPropertyName("endpoint_url")]
    public string? EndpointUrl { get; set; }

    /// <summary>
    /// The comma-separated list of action names (e.g. <c>event.published</c>,
    /// <c>attendee.updated</c>) that trigger this webhook.
    /// </summary>
    [JsonPropertyName("actions")]
    public string[]? Actions { get; set; }

    /// <summary>
    /// The unique identifier of the event this webhook is scoped to,
    /// or <see langword="null"/> if the webhook applies to all events in the organization.
    /// </summary>
    [JsonPropertyName("event_id")]
    public string? EventId { get; set; }

    /// <summary>The UTC date and time when this webhook was created.</summary>
    [JsonPropertyName("created")]
    public DateTime? Created { get; set; }

    /// <summary>The unique identifier of the user who owns this webhook.</summary>
    [JsonPropertyName("user_id")]
    public string? UserId { get; set; }
}

/// <summary>
/// A paged list of <see cref="Webhook"/> objects returned by the Eventbrite API.
/// </summary>
public record WebhookListResponse
{
    /// <summary>The webhooks on the current page.</summary>
    [JsonPropertyName("webhooks")]
    public Webhook[]? Webhooks { get; set; }

    /// <summary>Pagination metadata for retrieving additional pages.</summary>
    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; set; }
}
