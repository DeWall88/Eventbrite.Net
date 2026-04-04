using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A purchasable ticket variant within a ticket class, as returned by the
/// tickets-for-sale endpoint, including pricing, availability, and display metadata.
/// </summary>
public record TicketVariantForSale
{
    /// <summary>The unique identifier of this ticket variant.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The variant category grouping (e.g. <c>"standard"</c>, <c>"vip"</c>).</summary>
    [JsonPropertyName("category")]
    public string? Category { get; set; }

    /// <summary><see langword="true"/> if this is the primary (default) variant for the ticket class.</summary>
    [JsonPropertyName("primary")]
    public bool? Primary { get; set; }

    /// <summary>A short code identifying the variant.</summary>
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    /// <summary>The internal name of the variant.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The public-facing display name shown to buyers.</summary>
    [JsonPropertyName("display_name")]
    public string? DisplayName { get; set; }

    /// <summary>A plain-text description of what this variant includes.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary><see langword="true"/> if this variant is free of charge.</summary>
    [JsonPropertyName("free")]
    public bool? Free { get; set; }

    /// <summary>The base ticket cost for this variant.</summary>
    [JsonPropertyName("cost")]
    public Currency? Cost { get; set; }

    /// <summary>The total cost including all fees and taxes.</summary>
    [JsonPropertyName("total_cost")]
    public Currency? TotalCost { get; set; }

    /// <summary>The service fee applied to this variant.</summary>
    [JsonPropertyName("fee")]
    public Currency? Fee { get; set; }

    /// <summary>The tax applied to this variant.</summary>
    [JsonPropertyName("tax")]
    public Currency? Tax { get; set; }

    /// <summary>The current on-sale status (e.g. <c>"AVAILABLE"</c>, <c>"SOLD_OUT"</c>).</summary>
    [JsonPropertyName("on_sale_status")]
    public string? OnSaleStatus { get; set; }

    /// <summary>The fixed discount amount applied to this variant, if any.</summary>
    [JsonPropertyName("amount_off")]
    public Currency? AmountOff { get; set; }

    /// <summary>The percentage discount applied to this variant as a formatted string (e.g. <c>"10.00"</c>).</summary>
    [JsonPropertyName("percent_off")]
    public string? PercentOff { get; set; }

    /// <summary>The hex color code associated with this variant for display purposes.</summary>
    [JsonPropertyName("color")]
    public string? Color { get; set; }

    /// <summary>The Eventbrite media identifier for the variant's image.</summary>
    [JsonPropertyName("image_id")]
    public string? ImageId { get; set; }
}
