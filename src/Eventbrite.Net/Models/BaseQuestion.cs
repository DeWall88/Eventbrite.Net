using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Abstract base record for all Eventbrite question types, providing the shared
/// fields common to both canned questions and custom questions.
/// </summary>
public record BaseQuestion : EventbriteObject
{
    /// <summary>The question text in plain-text and HTML forms.</summary>
    [JsonPropertyName("question")]
    public MultipartText? Question { get; set; }

    /// <summary><see langword="true"/> if the attendee must answer this question before completing checkout.</summary>
    [JsonPropertyName("required")]
    public bool? Required { get; set; }

    /// <summary><see langword="true"/> if the attendee's answer is printed on the order confirmation.</summary>
    [JsonPropertyName("display_answer_on_order")]
    public bool? DisplayAnswerOnOrder { get; set; }

    /// <summary>The question input type (e.g. <c>"text"</c>, <c>"radio"</c>, <c>"checkbox"</c>, <c>"dropdown"</c>).</summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>Who answers the question: <c>"attendee"</c> (each ticket holder) or <c>"order"</c> (once per order).</summary>
    [JsonPropertyName("respondent")]
    public string? Respondent { get; set; }

    /// <summary>The available answer choices for multi-choice question types.</summary>
    [JsonPropertyName("choices")]
    public string[]? Choices { get; set; }

    /// <summary>The ticket class identifiers this question applies to; empty means all ticket classes.</summary>
    [JsonPropertyName("ticket_classes")]
    public string[]? TicketClasses { get; set; }

    /// <summary>The identifier of the parent question that controls conditional display of this question.</summary>
    [JsonPropertyName("parent_id")]
    public string? ParentId { get; set; }

    /// <summary>The parent question's choice that must be selected to reveal this question.</summary>
    [JsonPropertyName("parent_choice_id")]
    public string? ParentChoiceId { get; set; }

    /// <summary>The display sort order of this question relative to others on the checkout form.</summary>
    [JsonPropertyName("sorting")]
    public int? Sorting { get; set; }
}
