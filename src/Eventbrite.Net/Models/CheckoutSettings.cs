using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// The payment and checkout configuration for an event, specifying the
/// accepted checkout method, currency, and any offline payment instructions.
/// </summary>
public record CheckoutSettings
{
    /// <summary>The UTC date and time when these checkout settings were created.</summary>
    [JsonPropertyName("created")]
    public DateTime? Created { get; set; }

    /// <summary>The UTC date and time when these checkout settings were last modified.</summary>
    [JsonPropertyName("changed")]
    public DateTime? Changed { get; set; }

    /// <summary>The ISO 3166-1 alpha-2 country code for the event's payment region.</summary>
    [JsonPropertyName("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The ISO 4217 currency code used for ticket sales (e.g. <c>USD</c>, <c>EUR</c>).</summary>
    [JsonPropertyName("currency_code")]
    public string? CurrencyCode { get; set; }

    /// <summary>
    /// The primary checkout method for this event
    /// (e.g. <c>eventbrite</c>, <c>paypal</c>, <c>offline</c>).
    /// </summary>
    [JsonPropertyName("checkout_method")]
    public string? CheckoutMethod { get; set; }

    /// <summary>
    /// The offline payment options available for this event, each carrying
    /// a payment method label and buyer instructions.
    /// </summary>
    [JsonPropertyName("offline_settings")]
    public OfflineSettings[]? OfflineSettings { get; set; }

    /// <summary>The vault identifier of the organizer's saved payment instrument.</summary>
    [JsonPropertyName("user_instrument_vault_id")]
    public string? UserInstrumentVaultId { get; set; }
}

/// <summary>
/// Describes a single offline payment option available during checkout,
/// pairing a payment method label with buyer-facing instructions.
/// </summary>
public record OfflineSettings
{
    /// <summary>
    /// The offline payment method accepted
    /// (e.g. <c>cash</c>, <c>check</c>, <c>invoice</c>).
    /// </summary>
    [JsonPropertyName("payment_method")]
    public string? PaymentMethod { get; set; }

    /// <summary>Instructions displayed to the buyer on how to complete the offline payment.</summary>
    [JsonPropertyName("instructions")]
    public string? Instructions { get; set; }
}
