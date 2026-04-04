using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// The simplified cost breakdown for a single attendee's ticket,
/// showing the key fee and tax components without full line-item detail.
/// </summary>
public record AttendeeCost
{
    /// <summary>The ticket face value before fees and taxes.</summary>
    [JsonPropertyName("base_price")]
    public Currency? BasePrice { get; set; }

    /// <summary>The Eventbrite platform service fee for this attendee's ticket.</summary>
    [JsonPropertyName("eventbrite_fee")]
    public Currency? EventbriteFee { get; set; }

    /// <summary>The tax collected on this attendee's ticket.</summary>
    [JsonPropertyName("tax")]
    public Currency? Tax { get; set; }

    /// <summary>The payment-processing fee for this attendee's ticket.</summary>
    [JsonPropertyName("payment_fee")]
    public Currency? PaymentFee { get; set; }

    /// <summary>The total amount charged to the attendee including all fees and taxes.</summary>
    [JsonPropertyName("gross")]
    public Currency? Gross { get; set; }
}
