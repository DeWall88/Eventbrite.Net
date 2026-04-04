using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// The order confirmation message settings for a specific ticket class on an event.
/// </summary>
public record TicketClassConfirmationSettings
{
    /// <summary>The unique identifier of the ticket class these settings apply to.</summary>
    [JsonPropertyName("ticket_class_id")]
    public string? TicketClassId { get; set; }

    /// <summary>The unique identifier of the event these settings apply to.</summary>
    [JsonPropertyName("event_id")]
    public string? EventId { get; set; }

    /// <summary>The custom confirmation message shown to buyers of this ticket class after purchase.</summary>
    [JsonPropertyName("confirmation_message")]
    public MultipartText? ConfirmationMessage { get; set; }
}
