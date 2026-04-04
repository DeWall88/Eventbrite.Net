using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents a named seat hold that reserves a block of capacity within an
/// inventory tier or event, tracking how many seats are sold, pending, or total.
/// </summary>
public record Hold
{
    /// <summary>The unique identifier of this hold.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The unique identifier of the event this hold belongs to.</summary>
    [JsonPropertyName("event_id")]
    public string? EventId { get; set; }

    /// <summary>The display name of this hold.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>A short abbreviation used to label this hold on seat maps.</summary>
    [JsonPropertyName("abbreviation")]
    public string? Abbreviation { get; set; }

    /// <summary>The display sort order of this hold relative to others in the same tier.</summary>
    [JsonPropertyName("sort_order")]
    public int? SortOrder { get; set; }

    /// <summary>The hex color code used to represent this hold on the seat map.</summary>
    [JsonPropertyName("color")]
    public string? Color { get; set; }

    /// <summary>The number of seats in this hold that have been sold.</summary>
    [JsonPropertyName("quantity_sold")]
    public int? QuantitySold { get; set; }

    /// <summary>The total number of seats reserved by this hold.</summary>
    [JsonPropertyName("quantity_total")]
    public int? QuantityTotal { get; set; }

    /// <summary>The number of seats in this hold with a pending (incomplete) order.</summary>
    [JsonPropertyName("quantity_pending")]
    public int? QuantityPending { get; set; }
}
