using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A ticket class entry within a <see cref="TicketRule"/>.
/// </summary>
public record TicketRuleTicket
{
    /// <summary>The unique identifier of the ticket class.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The unique identifier of the event this ticket class belongs to.</summary>
    [JsonPropertyName("event_id")]
    public string? EventId { get; set; }

    /// <summary>The unique identifier of the inventory tier this ticket class belongs to, if any.</summary>
    [JsonPropertyName("inventory_tier_id")]
    public string? InventoryTierId { get; set; }

    /// <summary>The display name of the inventory tier, if applicable.</summary>
    [JsonPropertyName("inventory_tier_name")]
    public string? InventoryTierName { get; set; }

    /// <summary>The number of tickets of this class that have been sold.</summary>
    [JsonPropertyName("quantity_sold")]
    public int? QuantitySold { get; set; }

    /// <summary>The current on-sale status of the ticket class (e.g. <c>"AVAILABLE"</c>, <c>"SOLD_OUT"</c>).</summary>
    [JsonPropertyName("on_sale_status")]
    public string? OnSaleStatus { get; set; }

    /// <summary>The current cost of the ticket class.</summary>
    [JsonPropertyName("cost")]
    public Currency? Cost { get; set; }
}
