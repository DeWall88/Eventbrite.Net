using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A paged list of <see cref="Order"/> objects returned by order list endpoints.
/// </summary>
public record OrderListResponse
{
    /// <summary>Pagination metadata for retrieving additional pages.</summary>
    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; set; }

    /// <summary>The orders returned on the current page.</summary>
    [JsonPropertyName("orders")]
    public Order[]? Orders { get; set; }
}

/// <summary>
/// Represents a completed purchase order on Eventbrite, containing the buyer's details,
/// full cost breakdown, and the attendee records associated with the order.
/// </summary>
public record Order : EventbriteObject
{
    /// <summary>The UTC date and time when the order was created.</summary>
    [JsonPropertyName("created")]
    public DateTime? Created { get; set; }

    /// <summary>The UTC date and time when the order was last modified.</summary>
    [JsonPropertyName("changed")]
    public DateTime? Changed { get; set; }

    /// <summary>The full name of the ticket buyer.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The first name of the ticket buyer.</summary>
    [JsonPropertyName("first_name")]
    public string? FirstName { get; set; }

    /// <summary>The last name of the ticket buyer.</summary>
    [JsonPropertyName("last_name")]
    public string? LastName { get; set; }

    /// <summary>The email address of the ticket buyer.</summary>
    [JsonPropertyName("email")]
    public string? Email { get; set; }

    /// <summary>The full cost breakdown for this order.</summary>
    [JsonPropertyName("costs")]
    public OrderCosts? Costs { get; set; }

    /// <summary>The unique identifier of the event this order is for.</summary>
    [JsonPropertyName("event_id")]
    public string? EventId { get; set; }

    /// <summary>The expanded event object; populated when the <c>event</c> expansion is requested.</summary>
    [JsonPropertyName("event")]
    public Event? Event { get; set; }

    /// <summary>The attendee records created as part of this order.</summary>
    [JsonPropertyName("attendees")]
    public Attendee[]? Attendees { get; set; }

    /// <summary>The number of seconds remaining before the checkout session expires, or <see langword="null"/> if the order is complete.</summary>
    [JsonPropertyName("time_remaining")]
    public int? TimeRemaining { get; set; }

    /// <summary>The current status of the order (e.g. <c>"placed"</c>, <c>"refunded"</c>, <c>"cancelled"</c>).</summary>
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    /// <summary>The promotional or discount code applied to this order, if any.</summary>
    [JsonPropertyName("promo_code")]
    public string? PromoCode { get; set; }

    /// <summary>The ticket buyer settings that were in effect when this order was placed.</summary>
    [JsonPropertyName("ticket_buyer_settings")]
    public TicketBuyerSettings? TicketBuyerSettings { get; set; }

    /// <summary>The buyer's marketing contact list opt-in preferences for this order.</summary>
    [JsonPropertyName("contact_list_preferences")]
    public ContactListPreferences? ContactListPreferences { get; set; }

    /// <summary>The buyer's post-event survey responses.</summary>
    [JsonPropertyName("survey_responses")]
    public Answer[]? SurveyResponses { get; set; }

    /// <summary>Identifiers of any refund requests associated with this order.</summary>
    [JsonPropertyName("refund_requests")]
    public string[]? RefundRequests { get; set; }
}

