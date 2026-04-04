using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Describes the current ticket-sales state of an event, including a
/// machine-readable status code, the date sales open, and an optional
/// display message shown to prospective buyers.
/// </summary>
public record EventSalesStatus
{
    /// <summary>
    /// The current sales state of the event
    /// (e.g. <c>available</c>, <c>sold_out</c>, <c>not_yet_on_sale</c>).
    /// </summary>
    [JsonPropertyName("sales_status")]
    public string? SalesStatus { get; set; }

    /// <summary>The date and time when ticket sales open, if sales have not yet started.</summary>
    [JsonPropertyName("start_sales_date")]
    public EventbriteDate? StartSalesDate { get; set; }

    /// <summary>The buyer-facing message associated with the current sales status.</summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    /// <summary>
    /// The display type of the status message
    /// (e.g. <c>ticket_availability</c>, <c>custom</c>).
    /// </summary>
    [JsonPropertyName("message_type")]
    public string? MessageType { get; set; }

    /// <summary>A machine-readable code identifying the specific message variant.</summary>
    [JsonPropertyName("message_code")]
    public string? MessageCode { get; set; }
}
