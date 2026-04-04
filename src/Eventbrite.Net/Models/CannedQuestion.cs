using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A pre-built Eventbrite question template that can be added to an event's checkout form,
/// such as "Date of Birth" or "Gender". Canned questions have a fixed structure but configurable inclusion.
/// </summary>
public record CannedQuestion : EventbriteObject
{
    /// <summary>The question text in plain-text and HTML forms.</summary>
    [JsonPropertyName("question")]
    public MultipartText? Question { get; set; }

    /// <summary>The question input type (e.g. <c>"text"</c>, <c>"radio"</c>, <c>"dropdown"</c>).</summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary><see langword="true"/> if the attendee must answer this question to complete checkout.</summary>
    [JsonPropertyName("required")]
    public bool? Required { get; set; }

    /// <summary><see langword="true"/> if this canned question is included on the event's checkout form.</summary>
    [JsonPropertyName("include")]
    public bool? Include { get; set; }

    /// <summary><see langword="true"/> if the organizer can edit the question text or options.</summary>
    [JsonPropertyName("editable")]
    public bool? Editable { get; set; }

    /// <summary>The available answer choices for multi-choice question types.</summary>
    [JsonPropertyName("choices")]
    public string[]? Choices { get; set; }

    /// <summary>The ticket class identifiers this question applies to; empty means all ticket classes.</summary>
    [JsonPropertyName("ticket_classes")]
    public string[]? TicketClasses { get; set; }

    /// <summary>The identifier of the logical group this question belongs to (e.g. contact info, demographics).</summary>
    [JsonPropertyName("group_id")]
    public string? GroupId { get; set; }

    /// <summary>The display header for the question's group, shown above the group on the checkout form.</summary>
    [JsonPropertyName("group_display_header")]
    public string? GroupDisplayHeader { get; set; }

    /// <summary>Who answers the question: <c>"attendee"</c> (each ticket holder) or <c>"order"</c> (once per order).</summary>
    [JsonPropertyName("respondent")]
    public string? Respondent { get; set; }

    /// <summary>The pre-filled default answer value for this question, if any.</summary>
    [JsonPropertyName("default_value")]
    public string? DefaultValue { get; set; }
}
