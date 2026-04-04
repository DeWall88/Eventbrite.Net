using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents a versioned structured-content page attached to an event,
/// containing an ordered collection of <see cref="StructuredContentModule"/>
/// and <see cref="StructuredContentWidget"/> blocks.
/// </summary>
public record StructuredContentPage
{
    /// <summary>
    /// The access type that controls who can view this page
    /// (e.g. <c>public</c> or <c>private</c>).
    /// </summary>
    [JsonPropertyName("access_type")]
    public string? AccessType { get; set; }

    /// <summary>The ordered list of content modules that make up the body of this page.</summary>
    [JsonPropertyName("modules")]
    public StructuredContentModule[]? Modules { get; set; }

    /// <summary>The widgets embedded on this page alongside the module content.</summary>
    [JsonPropertyName("widgets")]
    public StructuredContentWidget[]? Widgets { get; set; }

    /// <summary>The monotonically increasing version number of this page's content.</summary>
    [JsonPropertyName("page_version_number")]
    public int? PageVersionNumber { get; set; }

    /// <summary>Pagination metadata for retrieving additional modules or widgets.</summary>
    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; set; }

    /// <summary>
    /// The semantic purpose of this page within the event
    /// (e.g. <c>listing</c>, <c>confirmation</c>).
    /// </summary>
    [JsonPropertyName("purpose")]
    public string? Purpose { get; set; }

    /// <summary>Hypermedia links for actions available on this structured-content page.</summary>
    [JsonPropertyName("resource_uris")]
    public ResourceUris? ResourceUris { get; set; }
}
