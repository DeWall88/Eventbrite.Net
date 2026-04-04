using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// The reserved seat assignment for an attendee in an event that uses reserved seating.
/// </summary>
public record AssignedUnit
{
    /// <summary>The unique identifier of the assigned seat unit within the seat map.</summary>
    [JsonPropertyName("unit_id")]
    public string? UnitId { get; set; }

    /// <summary>A human-readable description of the seat location (e.g. <c>"Section A, Row 3, Seat 12"</c>).</summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>An image showing the seat's location within the venue.</summary>
    [JsonPropertyName("location_image")]
    public UnitLocationImage? LocationImage { get; set; }

    /// <summary>Short label strings for the seat unit (e.g. row letter, seat number).</summary>
    [JsonPropertyName("labels")]
    public string[]? Labels { get; set; }

    /// <summary>Display title strings for the seat unit sections (e.g. section name, row label).</summary>
    [JsonPropertyName("titles")]
    public string[]? Titles { get; set; }
}
