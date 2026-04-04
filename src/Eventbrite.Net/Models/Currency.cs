using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A monetary amount in a specific currency, as returned by the Eventbrite API.
/// </summary>
public record Currency
{
    /// <summary>The ISO 4217 currency code (e.g. <c>"USD"</c>, <c>"EUR"</c>).</summary>
    [JsonPropertyName("currency")]
    public string? CurrencyCode { get; set; }

    /// <summary>The amount in the currency's smallest unit (e.g. cents for USD).</summary>
    [JsonPropertyName("value")]
    public int? Value { get; set; }

    /// <summary>The amount expressed in the currency's major unit as a formatted string (e.g. <c>"10.00"</c>).</summary>
    [JsonPropertyName("major_value")]
    public string? MajorValue { get; set; }

    /// <summary>A human-readable, locale-formatted representation of the amount (e.g. <c>"$10.00"</c>).</summary>
    [JsonPropertyName("display")]
    public string? Display { get; set; }
}

