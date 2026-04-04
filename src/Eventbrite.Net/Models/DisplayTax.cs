using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents a named tax line item shown during checkout, pairing a display
/// label with the calculated tax amount.
/// </summary>
public record DisplayTax
{
    /// <summary>The human-readable name of the tax (e.g. <c>VAT</c>, <c>GST</c>).</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The tax amount expressed as a <see cref="Currency"/> value.</summary>
    [JsonPropertyName("tax")]
    public Currency? Tax { get; set; }
}
