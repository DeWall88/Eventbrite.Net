using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents an Eventbrite discount code that can reduce the price of one or more ticket classes.
/// </summary>
public record Discount
{
    /// <summary>The unique identifier of the discount.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The discount code string that buyers enter at checkout.</summary>
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    /// <summary>The discount type (e.g. <c>"coded"</c>, <c>"access"</c>, <c>"public"</c>).</summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>The date and time when the discount expires, as an ISO 8601 string.</summary>
    [JsonPropertyName("end_date")]
    public string? EndDate { get; set; }

    /// <summary>A relative offset from the event end date at which the discount expires.</summary>
    [JsonPropertyName("end_date_relative")]
    public string? EndDateRelative { get; set; }

    /// <summary>The fixed currency amount deducted from the ticket price, as a decimal string.</summary>
    [JsonPropertyName("amount_off")]
    public string? AmountOff { get; set; }

    /// <summary>The percentage deducted from the ticket price as a decimal string (e.g. <c>"10.00"</c> for 10%).</summary>
    [JsonPropertyName("percent_off")]
    public string? PercentOff { get; set; }

    /// <summary>The total number of times this discount code can be used, or <see langword="null"/> for unlimited.</summary>
    [JsonPropertyName("quantity_available")]
    public int? QuantityAvailable { get; set; }

    /// <summary>The number of times this discount code has been used.</summary>
    [JsonPropertyName("quantity_sold")]
    public int? QuantitySold { get; set; }

    /// <summary>The date and time when the discount becomes active, as an ISO 8601 string.</summary>
    [JsonPropertyName("start_date")]
    public string? StartDate { get; set; }

    /// <summary>A relative offset from the event start date at which the discount becomes active.</summary>
    [JsonPropertyName("start_date_relative")]
    public string? StartDateRelative { get; set; }

    /// <summary>The ticket class identifiers this discount applies to; empty means all ticket classes.</summary>
    [JsonPropertyName("ticket_class_ids")]
    public string[]? TicketClassIds { get; set; }

    /// <summary>The unique identifier of the event this discount is scoped to.</summary>
    [JsonPropertyName("event_id")]
    public string? EventId { get; set; }

    /// <summary>The unique identifier of the ticket group this discount is scoped to, if any.</summary>
    [JsonPropertyName("ticket_group_id")]
    public string? TicketGroupId { get; set; }

    /// <summary>The hold identifiers associated with this discount.</summary>
    [JsonPropertyName("hold_ids")]
    public string[]? HoldIds { get; set; }

    /// <summary>The expanded event object; populated when the <c>event</c> expansion is requested.</summary>
    [JsonPropertyName("event")]
    public Event? Event { get; set; }

    /// <summary>The expanded ticket group object; populated when the <c>ticket_group</c> expansion is requested.</summary>
    [JsonPropertyName("ticket_group")]
    public TicketGroup? TicketGroup { get; set; }
}

/// <summary>
/// A paged list of <see cref="Discount"/> objects returned by discount search endpoints.
/// </summary>
public record DiscountListResponse
{
    /// <summary>The discounts returned on the current page.</summary>
    [JsonPropertyName("discounts")]
    public Discount[]? Discounts { get; set; }

    /// <summary>Pagination metadata for retrieving additional pages.</summary>
    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; set; }
}

