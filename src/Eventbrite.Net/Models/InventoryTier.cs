using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents a named inventory tier that groups ticket classes and tracks
/// seat-map capacity within an event.
/// </summary>
public record InventoryTier
{
    /// <summary>The unique identifier of this inventory tier.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The unique identifier of the event this tier belongs to.</summary>
    [JsonPropertyName("event_id")]
    public string? EventId { get; set; }

    /// <summary>The display name of this inventory tier.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The numeric tier level used to order tiers within the event.</summary>
    [JsonPropertyName("tier")]
    public int? Tier { get; set; }

    /// <summary>The index of the seat map this tier is associated with.</summary>
    [JsonPropertyName("seatmap_number")]
    public int? SeatmapNumber { get; set; }

    /// <summary>The display sort order of this tier relative to other tiers.</summary>
    [JsonPropertyName("sort_order")]
    public int? SortOrder { get; set; }

    /// <summary>The hex color code used to represent this tier on the seat map.</summary>
    [JsonPropertyName("color")]
    public string? Color { get; set; }

    /// <summary>The total number of tickets allocated to this tier.</summary>
    [JsonPropertyName("quantity_total")]
    public int? QuantityTotal { get; set; }

    /// <summary>The number of tickets in this tier that have been sold.</summary>
    [JsonPropertyName("quantity_sold")]
    public int? QuantitySold { get; set; }

    /// <summary>The number of tickets in this tier with a pending order.</summary>
    [JsonPropertyName("quantity_pending")]
    public int? QuantityPending { get; set; }

    /// <summary>The maximum seating capacity defined for this tier.</summary>
    [JsonPropertyName("capacity_total")]
    public int? CapacityTotal { get; set; }

    /// <summary>
    /// <see langword="true"/> if sales in this tier count against the overall event capacity.
    /// </summary>
    [JsonPropertyName("count_against_event_capacity")]
    public bool? CountAgainstEventCapacity { get; set; }

    /// <summary>The unique identifier of the image associated with this tier.</summary>
    [JsonPropertyName("image_id")]
    public string? ImageId { get; set; }

    /// <summary>The identifiers of the ticket classes assigned to this tier.</summary>
    [JsonPropertyName("ticket_class_ids")]
    public string[]? TicketClassIds { get; set; }

    /// <summary>The seat holds currently applied within this tier.</summary>
    [JsonPropertyName("holds")]
    public Hold[]? Holds { get; set; }
}

/// <summary>
/// A paged list of <see cref="InventoryTier"/> objects returned by the Eventbrite API.
/// </summary>
public record InventoryTierListResponse
{
    /// <summary>The inventory tiers on the current page.</summary>
    [JsonPropertyName("inventory_tiers")]
    public InventoryTier[]? InventoryTiers { get; set; }

    /// <summary>Pagination metadata for retrieving additional pages.</summary>
    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; set; }
}
