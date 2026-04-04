using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A set of pricing and availability rules applied to one or more ticket classes on an event.
/// </summary>
public record TicketRule
{
    /// <summary>The unique identifier of the ticket rule.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The unique identifier of the event this rule applies to.</summary>
    [JsonPropertyName("event_id")]
    public string? EventId { get; set; }

    /// <summary>The display name of the rule.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>A plain-text description of the rule.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary><see langword="true"/> if the tickets governed by this rule are donation tickets.</summary>
    [JsonPropertyName("donation")]
    public bool? Donation { get; set; }

    /// <summary><see langword="true"/> if the Eventbrite fee is included in the ticket price rather than added on top.</summary>
    [JsonPropertyName("include_fee")]
    public bool? IncludeFee { get; set; }

    /// <summary><see langword="true"/> if the ticket description is hidden from buyers.</summary>
    [JsonPropertyName("hide_description")]
    public bool? HideDescription { get; set; }

    /// <summary>The date and time when sales governed by this rule begin, as an ISO 8601 string.</summary>
    [JsonPropertyName("sales_start")]
    public string? SalesStart { get; set; }

    /// <summary>The date and time when sales governed by this rule end, as an ISO 8601 string.</summary>
    [JsonPropertyName("sales_end")]
    public string? SalesEnd { get; set; }

    /// <summary>The minimum number of tickets that must be purchased per order under this rule.</summary>
    [JsonPropertyName("minimum_quantity")]
    public int? MinimumQuantity { get; set; }

    /// <summary>The maximum number of tickets that can be purchased per order under this rule.</summary>
    [JsonPropertyName("maximum_quantity")]
    public int? MaximumQuantity { get; set; }

    /// <summary><see langword="true"/> if tickets are automatically hidden outside of the sale window.</summary>
    [JsonPropertyName("auto_hide")]
    public bool? AutoHide { get; set; }

    /// <summary><see langword="true"/> if tickets governed by this rule are hidden from the public listing.</summary>
    [JsonPropertyName("hidden")]
    public bool? Hidden { get; set; }

    /// <summary>The ticket class entries subject to this rule.</summary>
    [JsonPropertyName("tickets")]
    public TicketRuleTicket[]? Tickets { get; set; }

    /// <summary>The sales channels through which these tickets can be sold (e.g. <c>"online"</c>, <c>"atd"</c>).</summary>
    [JsonPropertyName("sales_channels")]
    public string[]? SalesChannels { get; set; }

    /// <summary>The delivery methods available for tickets under this rule.</summary>
    [JsonPropertyName("delivery_methods")]
    public string[]? DeliveryMethods { get; set; }

    /// <summary>The display sort order of this rule relative to others on the event.</summary>
    [JsonPropertyName("sort_order")]
    public int? SortOrder { get; set; }
}
