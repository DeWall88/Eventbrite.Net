using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// An attendee's answer to a single checkout or survey question.
/// </summary>
public record Answer
{
    /// <summary>The unique identifier of the question this answer corresponds to.</summary>
    [JsonPropertyName("question_id")]
    public string? QuestionId { get; set; }

    /// <summary>The unique identifier of the attendee who provided this answer.</summary>
    [JsonPropertyName("attendee_id")]
    public string? AttendeeId { get; set; }

    /// <summary>The display text of the question as shown to the attendee.</summary>
    [JsonPropertyName("question")]
    public string? QuestionText { get; set; }

    /// <summary>The question type (e.g. <c>"text"</c>, <c>"radio"</c>, <c>"checkbox"</c>).</summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>The attendee's response value.</summary>
    [JsonPropertyName("answer")]
    public string? AnswerValue { get; set; }
}
