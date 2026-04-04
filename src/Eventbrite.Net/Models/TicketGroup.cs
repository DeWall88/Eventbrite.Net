using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A named collection of ticket classes that can be sold together or managed as a unit,
/// useful for package deals and cross-event ticket bundles.
/// </summary>
public record TicketGroup
{
    /// <summary>The unique identifier of the ticket group.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The display name of the ticket group.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The current status of the ticket group (e.g. <c>"live"</c>, <c>"draft"</c>).</summary>
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    /// <summary>The event-scoped ticket class identifiers included in this group.</summary>
    [JsonPropertyName("event_ticket_ids")]
    public string[]? EventTicketIds { get; set; }

    /// <summary>The purchasable ticket variants belonging to this group.</summary>
    [JsonPropertyName("tickets")]
    public TicketVariantForSale[]? Tickets { get; set; }
}
