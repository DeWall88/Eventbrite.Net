using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents an Eventbrite ticket class (ticket type) within an event,
/// defining pricing, availability, sale dates, and display behaviour.
/// </summary>
public record TicketClass : EventbriteObject
{
    /// <summary>The internal name of the ticket class.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The public-facing display name shown to buyers at checkout.</summary>
    [JsonPropertyName("display_name")]
    public string? DisplayName { get; set; }

    /// <summary>A plain-text description of what this ticket includes.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>The display sort order of this ticket class relative to others on the event.</summary>
    [JsonPropertyName("sorting")]
    public int? Sorting { get; set; }

    /// <summary>The cost breakdown for this ticket class.</summary>
    [JsonPropertyName("cost")]
    public TicketClassCost? Cost { get; set; }

    /// <summary>The fee breakdown for this ticket class.</summary>
    [JsonPropertyName("fee")]
    public TicketClassCost? Fee { get; set; }

    /// <summary><see langword="true"/> if this ticket is a donation ticket where the buyer sets the amount.</summary>
    [JsonPropertyName("donation")]
    public bool? Donation { get; set; }

    /// <summary><see langword="true"/> if this ticket class is free (zero cost).</summary>
    [JsonPropertyName("free")]
    public bool? Free { get; set; }

    /// <summary>The minimum number of tickets of this class that must be purchased per order.</summary>
    [JsonPropertyName("minimum_quantity")]
    public int? MinimumQuantity { get; set; }

    /// <summary>The maximum number of tickets of this class that can be purchased per order.</summary>
    [JsonPropertyName("maximum_quantity")]
    public int? MaximumQuantity { get; set; }

    /// <summary><see langword="true"/> if a PDF ticket is generated for this ticket class.</summary>
    [JsonPropertyName("has_pdf_ticket")]
    public bool? HasPdfTicket { get; set; }

    /// <summary>The delivery methods available for this ticket class (e.g. <c>"electronic"</c>, <c>"will_call"</c>).</summary>
    [JsonPropertyName("delivery_methods")]
    public string[]? DeliveryMethods { get; set; }

    /// <summary>The current on-sale status of the ticket class (e.g. <c>"AVAILABLE"</c>, <c>"SOLD_OUT"</c>).</summary>
    [JsonPropertyName("on_sale_status")]
    public string? OnSaleStatus { get; set; }

    /// <summary>The Eventbrite media identifier for the ticket class image.</summary>
    [JsonPropertyName("image_id")]
    public string? ImageId { get; set; }

    /// <summary>The total ticket capacity for this class.</summary>
    [JsonPropertyName("capacity")]
    public int? Capacity { get; set; }

    /// <summary>The number of tickets of this class that have been sold.</summary>
    [JsonPropertyName("quantity_sold")]
    public int? QuantitySold { get; set; }

    /// <summary><see langword="true"/> if this ticket class is hidden from the public event listing.</summary>
    [JsonPropertyName("hidden")]
    public bool? Hidden { get; set; }

    /// <summary>The date and time when sales for this ticket class begin, as an ISO 8601 string.</summary>
    [JsonPropertyName("sales_start")]
    public string? SalesStart { get; set; }

    /// <summary>The date and time when sales for this ticket class end, as an ISO 8601 string.</summary>
    [JsonPropertyName("sales_end")]
    public string? SalesEnd { get; set; }

    /// <summary>A relative time offset from the event end at which sales close (e.g. <c>"1h"</c>).</summary>
    [JsonPropertyName("sales_end_relative")]
    public string? SalesEndRelative { get; set; }

    /// <summary>The identifier of the ticket class that must sell out before this class goes on sale.</summary>
    [JsonPropertyName("sales_start_after")]
    public string? SalesStartAfter { get; set; }

    /// <summary><see langword="true"/> if the Eventbrite fee is absorbed into the ticket price rather than added on top.</summary>
    [JsonPropertyName("include_fee")]
    public bool? IncludeFee { get; set; }

    /// <summary><see langword="true"/> if the fee is split between the organizer and the buyer.</summary>
    [JsonPropertyName("split_fee")]
    public bool? SplitFee { get; set; }

    /// <summary><see langword="true"/> if the ticket class description is hidden from the buyer.</summary>
    [JsonPropertyName("hide_description")]
    public bool? HideDescription { get; set; }

    /// <summary><see langword="true"/> if the sale start and end dates are hidden from the buyer.</summary>
    [JsonPropertyName("hide_sale_dates")]
    public bool? HideSaleDates { get; set; }

    /// <summary><see langword="true"/> if the ticket class is automatically hidden outside of its sale window.</summary>
    [JsonPropertyName("auto_hide")]
    public bool? AutoHide { get; set; }

    /// <summary>The date and time before which auto-hiding is suppressed, as an ISO 8601 string.</summary>
    [JsonPropertyName("auto_hide_before")]
    public string? AutoHideBefore { get; set; }

    /// <summary>The date and time after which the ticket class is automatically hidden, as an ISO 8601 string.</summary>
    [JsonPropertyName("auto_hide_after")]
    public string? AutoHideAfter { get; set; }

    /// <summary>A custom message shown to the buyer on the order confirmation page for this ticket class.</summary>
    [JsonPropertyName("order_confirmation_message")]
    public string? OrderConfirmationMessage { get; set; }

    /// <summary><see langword="true"/> if secondary ticket assignment (transferring to another person) is enabled.</summary>
    [JsonPropertyName("secondary_assignment_enabled")]
    public bool? SecondaryAssignmentEnabled { get; set; }

    /// <summary>The unique identifier of the inventory tier this ticket class belongs to, if any.</summary>
    [JsonPropertyName("inventory_tier_id")]
    public string? InventoryTierId { get; set; }
}

/// <summary>
/// A paged list of <see cref="TicketClass"/> objects returned by ticket class list endpoints.
/// </summary>
public record TicketClassListResponse
{
    /// <summary>The ticket classes returned on the current page.</summary>
    [JsonPropertyName("ticket_classes")]
    public TicketClass[]? TicketClasses { get; set; }

    /// <summary>Pagination metadata for retrieving additional pages.</summary>
    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; set; }
}
