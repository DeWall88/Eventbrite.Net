using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents a physical mailing address as returned by the Eventbrite API,
/// including street lines, city, region, postal code, country, coordinates,
/// and pre-formatted localized display strings.
/// </summary>
public record Address
{
    /// <summary>The first line of the street address.</summary>
    [JsonPropertyName("address_1")]
    public string? Address1 { get; set; }

    /// <summary>The second line of the street address (suite, floor, etc.).</summary>
    [JsonPropertyName("address_2")]
    public string? Address2 { get; set; }

    /// <summary>The city or locality of the address.</summary>
    [JsonPropertyName("city")]
    public string? City { get; set; }

    /// <summary>The state, province, or region of the address.</summary>
    [JsonPropertyName("region")]
    public string? Region { get; set; }

    /// <summary>The postal or ZIP code of the address.</summary>
    [JsonPropertyName("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>The ISO 3166-1 alpha-2 country code of the address (e.g. <c>US</c>, <c>GB</c>).</summary>
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    /// <summary>The decimal latitude coordinate of the address location.</summary>
    [JsonPropertyName("latitude")]
    public string? Latitude { get; set; }

    /// <summary>The decimal longitude coordinate of the address location.</summary>
    [JsonPropertyName("longitude")]
    public string? Longitude { get; set; }

    /// <summary>A single-line, locale-aware formatted string of the full address.</summary>
    [JsonPropertyName("localized_address_display")]
    public string? LocalizedAddressDisplay { get; set; }

    /// <summary>A short locale-aware area string (typically city and region).</summary>
    [JsonPropertyName("localized_area_display")]
    public string? LocalizedAreaDisplay { get; set; }

    /// <summary>The address formatted as an ordered array of locale-aware lines for multi-line display.</summary>
    [JsonPropertyName("localized_multi_line_address_display")]
    public string[]? LocalizedMultiLineAddressDisplay { get; set; }
}
