using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Request body for updating a capacity tier.
/// </summary>
public record UpdateCapacityTierRequest
{
    /// <summary>
    /// The maximum capacity configured for the event.
    /// </summary>
    [JsonPropertyName("capacity_total")]
    public int? CapacityTotal { get; set; }

    /// <summary>
    /// <see langword="true"/> if capacity is manually set rather than derived from ticket classes.
    /// </summary>
    [JsonPropertyName("capacity_is_custom")]
    public bool? CapacityIsCustom { get; set; }
}
