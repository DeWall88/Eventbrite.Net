using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A collection of <see cref="Address"/> objects associated with an attendee,
/// covering home, shipping, work, and billing addresses.
/// </summary>
public record AttendeeAddresses
{
    /// <summary>The attendee's home address.</summary>
    [JsonPropertyName("home")]
    public Address? Home { get; set; }

    /// <summary>The address to which physical tickets or merchandise should be shipped.</summary>
    [JsonPropertyName("ship")]
    public Address? Ship { get; set; }

    /// <summary>The attendee's work address.</summary>
    [JsonPropertyName("work")]
    public Address? Work { get; set; }

    /// <summary>The attendee's billing address.</summary>
    [JsonPropertyName("bill")]
    public Address? Bill { get; set; }
}
