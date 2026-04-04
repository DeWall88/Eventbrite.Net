using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents a single attendee registration for an Eventbrite event,
/// including their profile, ticket details, costs, check-in status, and any survey answers.
/// </summary>
public record Attendee : EventbriteObject
{
    /// <summary>The UTC date and time when the attendee record was created.</summary>
    [JsonPropertyName("created")]
    public DateTime? Created { get; set; }

    /// <summary>The UTC date and time when the attendee record was last modified.</summary>
    [JsonPropertyName("changed")]
    public DateTime? Changed { get; set; }

    /// <summary>The unique identifier of the ticket class this attendee holds.</summary>
    [JsonPropertyName("ticket_class_id")]
    public string? TicketClassId { get; set; }

    /// <summary>The unique identifier of the ticket variant, if applicable.</summary>
    [JsonPropertyName("variant_id")]
    public string? VariantId { get; set; }

    /// <summary>The display name of the ticket class this attendee holds.</summary>
    [JsonPropertyName("ticket_class_name")]
    public string? TicketClassName { get; set; }

    /// <summary>The number of tickets held by this attendee record.</summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    /// <summary>The cost breakdown for this attendee's ticket.</summary>
    [JsonPropertyName("costs")]
    public AttendeeCost? Costs { get; set; }

    /// <summary>The attendee's personal profile information (name, email, etc.).</summary>
    [JsonPropertyName("profile")]
    public AttendeeProfile? Profile { get; set; }

    /// <summary>The attendee's shipping and home addresses.</summary>
    [JsonPropertyName("addresses")]
    public AttendeeAddresses? Addresses { get; set; }

    /// <summary>The questions presented to this attendee during checkout.</summary>
    [JsonPropertyName("questions")]
    public Question[]? Questions { get; set; }

    /// <summary>The attendee's answers to checkout questions.</summary>
    [JsonPropertyName("answers")]
    public Answer[]? Answers { get; set; }

    /// <summary>The barcodes or QR codes associated with this attendee's ticket(s).</summary>
    [JsonPropertyName("barcodes")]
    public AttendeeBarcode[]? Barcodes { get; set; }

    /// <summary>The team this attendee is assigned to, if any.</summary>
    [JsonPropertyName("team")]
    public AttendeeTeam? Team { get; set; }

    /// <summary>The affiliate tracking code associated with this registration, if any.</summary>
    [JsonPropertyName("affiliate")]
    public string? Affiliate { get; set; }

    /// <summary><see langword="true"/> if the attendee has been checked in at the event.</summary>
    [JsonPropertyName("checked_in")]
    public bool? CheckedIn { get; set; }

    /// <summary><see langword="true"/> if this attendee registration has been cancelled.</summary>
    [JsonPropertyName("cancelled")]
    public bool? Cancelled { get; set; }

    /// <summary><see langword="true"/> if this attendee registration has been refunded.</summary>
    [JsonPropertyName("refunded")]
    public bool? Refunded { get; set; }

    /// <summary>The current status of the attendee registration (e.g. <c>"attending"</c>, <c>"not_attending"</c>).</summary>
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    /// <summary>The unique identifier of the event this attendee is registered for.</summary>
    [JsonPropertyName("event_id")]
    public string? EventId { get; set; }

    /// <summary>The expanded event object; populated when the <c>event</c> expansion is requested.</summary>
    [JsonPropertyName("event")]
    public Event? Event { get; set; }

    /// <summary>The unique identifier of the order this attendee belongs to.</summary>
    [JsonPropertyName("order_id")]
    public string? OrderId { get; set; }

    /// <summary>The expanded order object; populated when the <c>order</c> expansion is requested.</summary>
    [JsonPropertyName("order")]
    public Order? Order { get; set; }

    /// <summary>The guest list identifier if this attendee was added via a guest list.</summary>
    [JsonPropertyName("guestlist_id")]
    public string? GuestlistId { get; set; }

    /// <summary>The name or identifier of who invited this attendee, if applicable.</summary>
    [JsonPropertyName("invited_by")]
    public string? InvitedBy { get; set; }

    /// <summary>The reserved seat assignment for this attendee, if the event uses reserved seating.</summary>
    [JsonPropertyName("assigned_unit")]
    public AssignedUnit? AssignedUnit { get; set; }

    /// <summary>The method by which this attendee's ticket is delivered (e.g. <c>"electronic"</c>).</summary>
    [JsonPropertyName("delivery_method")]
    public string? DeliveryMethod { get; set; }

    /// <summary>The attendee's marketing contact list preferences.</summary>
    [JsonPropertyName("contact_list_preferences")]
    public ContactListPreferences? ContactListPreferences { get; set; }

    /// <summary>The attendee's post-event survey responses.</summary>
    [JsonPropertyName("survey_responses")]
    public Answer[]? SurveyResponses { get; set; }
}

/// <summary>
/// A paged list of <see cref="Attendee"/> objects returned by attendee list endpoints.
/// </summary>
public record AttendeeListResponse
{
    /// <summary>The attendees returned on the current page.</summary>
    [JsonPropertyName("attendees")]
    public Attendee[]? Attendees { get; set; }

    /// <summary>Pagination metadata for retrieving additional pages.</summary>
    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; set; }
}
