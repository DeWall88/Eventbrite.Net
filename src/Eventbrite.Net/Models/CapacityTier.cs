using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Aggregated capacity and sales counters for an event, broken down by
/// pending, sold, and total quantities across the event's capacity tiers.
/// </summary>
public record CapacityTier
{
    /// <summary>The unique identifier of the event this capacity tier belongs to.</summary>
    [JsonPropertyName("event_id")]
    public string? EventId { get; set; }

    /// <summary>The number of tickets with a pending (incomplete) order.</summary>
    [JsonPropertyName("quantity_pending")]
    public int? QuantityPending { get; set; }

    /// <summary>The number of tickets that have been sold.</summary>
    [JsonPropertyName("quantity_sold")]
    public int? QuantitySold { get; set; }

    /// <summary>The total number of tickets allocated across all ticket classes.</summary>
    [JsonPropertyName("quantity_total")]
    public int? QuantityTotal { get; set; }

    /// <summary>The number of capacity units currently held in a pending state.</summary>
    [JsonPropertyName("capacity_pending")]
    public int? CapacityPending { get; set; }

    /// <summary>The number of capacity units consumed by completed sales.</summary>
    [JsonPropertyName("capacity_sold")]
    public int? CapacitySold { get; set; }

    /// <summary>The maximum capacity configured for this tier.</summary>
    [JsonPropertyName("capacity_total")]
    public int? CapacityTotal { get; set; }

    /// <summary>
    /// <see langword="true"/> if the capacity limit was set manually rather than
    /// derived from ticket class quantities.
    /// </summary>
    [JsonPropertyName("capacity_is_custom")]
    public bool? CapacityIsCustom { get; set; }

    /// <summary>The seat holds currently applied within this capacity tier.</summary>
    [JsonPropertyName("holds")]
    public Hold[]? Holds { get; set; }
}
