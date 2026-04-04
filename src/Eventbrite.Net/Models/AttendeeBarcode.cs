using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A barcode or QR code associated with an attendee's ticket,
/// used for check-in at the event.
/// </summary>
public record AttendeeBarcode
{
    /// <summary>The barcode string value scanned at check-in.</summary>
    [JsonPropertyName("barcode")]
    public string? Barcode { get; set; }

    /// <summary>The current status of the barcode (e.g. <c>"unused"</c>, <c>"used"</c>).</summary>
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    /// <summary>The UTC date and time when the barcode was created.</summary>
    [JsonPropertyName("created")]
    public DateTime? Created { get; set; }

    /// <summary>The UTC date and time when the barcode was last modified.</summary>
    [JsonPropertyName("changed")]
    public DateTime? Changed { get; set; }

    /// <summary>The check-in type code associated with this barcode.</summary>
    [JsonPropertyName("checkin_type")]
    public int? CheckinType { get; set; }

    /// <summary><see langword="true"/> if the ticket has been physically printed.</summary>
    [JsonPropertyName("is_printed")]
    public bool? IsPrinted { get; set; }
}
