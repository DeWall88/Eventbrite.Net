using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents a single occurrence within a recurring event series,
/// identified by its own start/end dates, listing URL, and publication status.
/// </summary>
public record EventSeriesDate
{
    /// <summary>The unique identifier of this series occurrence.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The start date and time of this series occurrence.</summary>
    [JsonPropertyName("start")]
    public EventbriteDate? Start { get; set; }

    /// <summary>The end date and time of this series occurrence.</summary>
    [JsonPropertyName("end")]
    public EventbriteDate? End { get; set; }

    /// <summary>The public listing URL for this series occurrence.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// The publication status of this occurrence
    /// (e.g. <c>live</c>, <c>draft</c>, <c>canceled</c>).
    /// </summary>
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    /// <summary>The locale used to format dates and currency for this occurrence.</summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }
}
