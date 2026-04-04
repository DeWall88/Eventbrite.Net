using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Configures the post-purchase experience for ticket buyers on a specific event,
/// including confirmation messages, refund policy, post-event surveys, and redirect behaviour.
/// </summary>
public record TicketBuyerSettings
{
    /// <summary>The order confirmation message shown to buyers after purchase.</summary>
    [JsonPropertyName("confirmation_message")]
    public MultipartText? ConfirmationMessage { get; set; }

    /// <summary>Pre-event instructions displayed to ticket buyers.</summary>
    [JsonPropertyName("instructions")]
    public MultipartText? Instructions { get; set; }

    /// <summary>The unique identifier of the event these settings apply to.</summary>
    [JsonPropertyName("event_id")]
    public string? EventId { get; set; }

    /// <summary><see langword="true"/> if attendees are permitted to submit online refund requests.</summary>
    [JsonPropertyName("refund_request_enabled")]
    public bool? RefundRequestEnabled { get; set; }

    /// <summary>A URL to redirect the buyer to after completing their purchase, or <see langword="null"/> to stay on the confirmation page.</summary>
    [JsonPropertyName("redirect_url")]
    public string? RedirectUrl { get; set; }

    /// <summary>A message shown when ticket sales have ended for the event.</summary>
    [JsonPropertyName("sales_ended_message")]
    public string? SalesEndedMessage { get; set; }

    /// <summary><see langword="true"/> if attendees are allowed to update their own registration details after purchase.</summary>
    [JsonPropertyName("allow_attendee_update")]
    public bool? AllowAttendeeUpdate { get; set; }

    /// <summary>The display name of the post-event survey.</summary>
    [JsonPropertyName("survey_name")]
    public string? SurveyName { get; set; }

    /// <summary>Introductory text shown at the top of the post-event survey.</summary>
    [JsonPropertyName("survey_info")]
    public string? SurveyInfo { get; set; }

    /// <summary>The time limit in minutes for completing the post-event survey.</summary>
    [JsonPropertyName("survey_time_limit")]
    public int? SurveyTimeLimit { get; set; }

    /// <summary>Defines who the post-event survey is sent to (e.g. <c>"order"</c> or <c>"attendee"</c>).</summary>
    [JsonPropertyName("survey_respondent")]
    public string? SurveyRespondent { get; set; }

    /// <summary>The ticket class identifiers whose buyers receive the post-event survey.</summary>
    [JsonPropertyName("survey_ticket_classes")]
    public string[]? SurveyTicketClasses { get; set; }

    /// <summary>Per-ticket-class confirmation message overrides.</summary>
    [JsonPropertyName("ticket_class_confirmation_settings")]
    public TicketClassConfirmationSettings[]? TicketClassConfirmationSettings { get; set; }
}
