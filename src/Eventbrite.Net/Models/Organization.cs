using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents an Eventbrite organization (account) that owns events, venues, and other resources.
/// </summary>
public record Organization : EventbriteObject
{
    /// <summary>The Eventbrite resource type discriminator (e.g. <c>"organization"</c>).</summary>
    [JsonPropertyName("_type")]
    public string? Type { get; set; }

    /// <summary>The display name of the organization.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The industry vertical the organization operates in (e.g. <c>"music"</c>).</summary>
    [JsonPropertyName("vertical")]
    public string? Vertical { get; set; }

    /// <summary>The unique identifier of the parent organization, if this is a sub-organization.</summary>
    [JsonPropertyName("parent_id")]
    public string? ParentId { get; set; }

    /// <summary>The BCP 47 locale code associated with the organization (e.g. <c>"en_US"</c>).</summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>The UTC date and time when the organization was created.</summary>
    [JsonPropertyName("created")]
    public DateTime? CreatedOn { get; set; }

    /// <summary>The Eventbrite media identifier for the organization's logo image.</summary>
    [JsonPropertyName("image_id")]
    public string? ImageId { get; set; }
}

/// <summary>
/// A paged list of <see cref="Organization"/> objects returned by organization list endpoints.
/// </summary>
public record OrganizationListResponse
{
    /// <summary>The organizations returned on the current page.</summary>
    [JsonPropertyName("organizations")]
    public Organization[]? Organizations { get; set; }

    /// <summary>Pagination metadata for retrieving additional pages.</summary>
    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; set; }
}
