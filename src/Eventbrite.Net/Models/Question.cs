using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A simplified question record as embedded in an attendee or order response,
/// containing only the label, type, and whether it is required.
/// </summary>
public record Question
{
    /// <summary>The unique identifier of the question.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The display label of the question shown to the attendee.</summary>
    [JsonPropertyName("label")]
    public string? Label { get; set; }

    /// <summary>The question input type (e.g. <c>"text"</c>, <c>"radio"</c>, <c>"checkbox"</c>).</summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary><see langword="true"/> if the attendee must answer this question to complete checkout.</summary>
    [JsonPropertyName("required")]
    public bool? Required { get; set; }
}

/// <summary>
/// A paged list of <see cref="Question"/> objects returned by question list endpoints.
/// </summary>
public record QuestionListResponse
{
    /// <summary>The questions returned on the current page.</summary>
    [JsonPropertyName("questions")]
    public Question[]? Questions { get; set; }

    /// <summary>Pagination metadata for retrieving additional pages.</summary>
    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; set; }
}
