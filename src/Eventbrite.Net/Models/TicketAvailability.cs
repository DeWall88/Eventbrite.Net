using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A summary of ticket availability for an event, as returned in the
/// <c>ticket_availability</c> expansion.
/// </summary>
public record TicketAvailability
{
    /// <summary><see langword="true"/> if at least one ticket class still has tickets available for purchase.</summary>
    [JsonPropertyName("has_available_tickets")]
    public bool? HasAvailableTickets { get; set; }

    /// <summary>The lowest ticket price currently available for this event.</summary>
    [JsonPropertyName("minimum_ticket_price")]
    public Currency? MinimumTicketPrice { get; set; }

    /// <summary>The highest ticket price currently available for this event.</summary>
    [JsonPropertyName("maximum_ticket_price")]
    public Currency? MaximumTicketPrice { get; set; }

    /// <summary><see langword="true"/> if all ticket classes for the event are sold out.</summary>
    [JsonPropertyName("is_sold_out")]
    public bool? IsSoldOut { get; set; }

    /// <summary>The date and time when ticket sales open for this event.</summary>
    [JsonPropertyName("start_sales_date")]
    public EventbriteDate? StartSalesDate { get; set; }

    /// <summary><see langword="true"/> if a waitlist is available for sold-out tickets.</summary>
    [JsonPropertyName("waitlist_available")]
    public bool? WaitlistAvailable { get; set; }
}
