using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// The pricing breakdown for a ticket class, separating the buyer-facing cost
/// from the actual amounts and applied fees.
/// </summary>
public record TicketClassCost
{
    /// <summary>The net ticket cost after any discounts, excluding fees.</summary>
    [JsonPropertyName("actual_cost")]
    public Currency? ActualCost { get; set; }

    /// <summary>The net fee amount after any discounts.</summary>
    [JsonPropertyName("actual_fee")]
    public Currency? ActualFee { get; set; }

    /// <summary>The displayed ticket cost shown to the buyer.</summary>
    [JsonPropertyName("cost")]
    public Currency? Cost { get; set; }

    /// <summary>The displayed service fee shown to the buyer.</summary>
    [JsonPropertyName("fee")]
    public Currency? Fee { get; set; }

    /// <summary>The tax amount applied to this ticket class.</summary>
    [JsonPropertyName("tax")]
    public Currency? Tax { get; set; }
}
