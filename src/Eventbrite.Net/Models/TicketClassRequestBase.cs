using System.Text.Json.Serialization;

namespace Eventbrite.Models;

#pragma warning disable CS1591

/// <summary>
/// Shared writable fields for ticket class create and update requests.
/// </summary>
public abstract record TicketClassRequestBase
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("display_name")]
    public string? DisplayName { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("sorting")]
    public int? Sorting { get; set; }

    [JsonPropertyName("donation")]
    public bool? Donation { get; set; }

    [JsonPropertyName("minimum_quantity")]
    public int? MinimumQuantity { get; set; }

    [JsonPropertyName("maximum_quantity")]
    public int? MaximumQuantity { get; set; }

    [JsonPropertyName("has_pdf_ticket")]
    public bool? HasPdfTicket { get; set; }

    [JsonPropertyName("delivery_methods")]
    public string[]? DeliveryMethods { get; set; }

    [JsonPropertyName("image_id")]
    public string? ImageId { get; set; }

    [JsonPropertyName("capacity")]
    public int? Capacity { get; set; }

    [JsonPropertyName("hidden")]
    public bool? Hidden { get; set; }

    [JsonPropertyName("sales_start")]
    public string? SalesStart { get; set; }

    [JsonPropertyName("sales_end")]
    public string? SalesEnd { get; set; }

    [JsonPropertyName("sales_end_relative")]
    public string? SalesEndRelative { get; set; }

    [JsonPropertyName("sales_start_after")]
    public string? SalesStartAfter { get; set; }

    [JsonPropertyName("include_fee")]
    public bool? IncludeFee { get; set; }

    [JsonPropertyName("split_fee")]
    public bool? SplitFee { get; set; }

    [JsonPropertyName("hide_description")]
    public bool? HideDescription { get; set; }

    [JsonPropertyName("hide_sale_dates")]
    public bool? HideSaleDates { get; set; }

    [JsonPropertyName("auto_hide")]
    public bool? AutoHide { get; set; }

    [JsonPropertyName("auto_hide_before")]
    public string? AutoHideBefore { get; set; }

    [JsonPropertyName("auto_hide_after")]
    public string? AutoHideAfter { get; set; }

    [JsonPropertyName("order_confirmation_message")]
    public string? OrderConfirmationMessage { get; set; }

    [JsonPropertyName("secondary_assignment_enabled")]
    public bool? SecondaryAssignmentEnabled { get; set; }

    [JsonPropertyName("inventory_tier_id")]
    public string? InventoryTierId { get; set; }
}

#pragma warning restore CS1591
