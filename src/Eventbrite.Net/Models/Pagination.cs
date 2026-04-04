using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Cursor-based pagination metadata returned by Eventbrite list endpoints.
/// Use <see cref="Continuation"/> with the next request to advance through result pages.
/// </summary>
public record Pagination
{
    /// <summary>Total number of objects across all pages.</summary>
    [JsonPropertyName("object_count")]
    public int? ObjectCount { get; set; }

    /// <summary>Opaque token to pass as the <c>continuation</c> query parameter to retrieve the next page; <see langword="null"/> on the last page.</summary>
    [JsonPropertyName("continuation")]
    public string? Continuation { get; set; }

    /// <summary>Total number of pages available.</summary>
    [JsonPropertyName("page_count")]
    public int? PageCount { get; set; }

    /// <summary>Maximum number of objects returned per page.</summary>
    [JsonPropertyName("page_size")]
    public int? PageSize { get; set; }

    /// <summary><see langword="true"/> if additional pages exist beyond the current one.</summary>
    [JsonPropertyName("has_more_items")]
    public bool? HasMoreItems { get; set; }

    /// <summary>One-based index of the current page within the full result set.</summary>
    [JsonPropertyName("page_number")]
    public int? PageNumber { get; set; }
}
