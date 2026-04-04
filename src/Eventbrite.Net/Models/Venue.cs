using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents a physical venue where an Eventbrite event takes place.
/// </summary>
public record Venue : EventbriteObject
{
    /// <summary>The display name of the venue.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The full address of the venue.</summary>
    [JsonPropertyName("address")]
    public Address? Address { get; set; }

    /// <summary>Any age restriction imposed by the venue (e.g. <c>"18+"</c>).</summary>
    [JsonPropertyName("age_restriction")]
    public string? AgeRestriction { get; set; }

    /// <summary>The maximum attendee capacity of the venue.</summary>
    [JsonPropertyName("capacity")]
    public int? Capacity { get; set; }

    /// <summary>The geographic latitude of the venue as a decimal string.</summary>
    [JsonPropertyName("latitude")]
    public string? Latitude { get; set; }

    /// <summary>The geographic longitude of the venue as a decimal string.</summary>
    [JsonPropertyName("longitude")]
    public string? Longitude { get; set; }
}

/// <summary>
/// A paged list of <see cref="Venue"/> objects returned by venue list endpoints.
/// </summary>
public record VenueListResponse
{
    /// <summary>The venues returned on the current page.</summary>
    [JsonPropertyName("venues")]
    public Venue[]? Venues { get; set; }

    /// <summary>Pagination metadata for retrieving additional pages.</summary>
    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; set; }
}
