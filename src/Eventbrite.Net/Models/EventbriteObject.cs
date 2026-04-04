using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Abstract base record for all Eventbrite API objects.
/// Provides the common <see cref="Id"/> and <see cref="ResourceUri"/> properties
/// present on every top-level Eventbrite resource.
/// </summary>
public abstract record EventbriteObject
{
    /// <summary>The unique Eventbrite identifier for this resource.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The canonical REST URI that can be used to retrieve this resource directly from the Eventbrite API.</summary>
    [JsonPropertyName("resource_uri")]
    public string? ResourceUri { get; set; }
}
