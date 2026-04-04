using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Describes an external ticketing provider used for an event whose tickets
/// are sold outside of Eventbrite, including the provider URL, price range,
/// and sales window.
/// </summary>
public record ExternalTicketing
{
    /// <summary>The URL of the external ticketing page where attendees can purchase tickets.</summary>
    [JsonPropertyName("external_url")]
    public string? ExternalUrl { get; set; }

    /// <summary>The display name of the external ticketing provider (e.g. <c>Ticketmaster</c>).</summary>
    [JsonPropertyName("ticketing_provider_name")]
    public string? TicketingProviderName { get; set; }

    /// <summary><see langword="true"/> if all tickets offered through the external provider are free.</summary>
    [JsonPropertyName("is_free")]
    public bool? IsFree { get; set; }

    /// <summary>The lowest ticket price available through the external provider.</summary>
    [JsonPropertyName("minimum_ticket_price")]
    public Currency? MinimumTicketPrice { get; set; }

    /// <summary>The highest ticket price available through the external provider.</summary>
    [JsonPropertyName("maximum_ticket_price")]
    public Currency? MaximumTicketPrice { get; set; }

    /// <summary>The date and time string representing when external ticket sales open.</summary>
    [JsonPropertyName("sales_start")]
    public string? SalesStart { get; set; }

    /// <summary>The date and time string representing when external ticket sales close.</summary>
    [JsonPropertyName("sales_end")]
    public string? SalesEnd { get; set; }
}
