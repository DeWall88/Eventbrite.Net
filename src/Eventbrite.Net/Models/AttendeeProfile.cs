using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Personal profile information collected from an attendee during event registration.
/// </summary>
public record AttendeeProfile
{
    /// <summary>The attendee's full display name.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The attendee's email address.</summary>
    [JsonPropertyName("email")]
    public string? Email { get; set; }

    /// <summary>The attendee's first name.</summary>
    [JsonPropertyName("first_name")]
    public string? FirstName { get; set; }

    /// <summary>The attendee's last name.</summary>
    [JsonPropertyName("last_name")]
    public string? LastName { get; set; }

    /// <summary>An honorific prefix (e.g. <c>"Mr."</c>, <c>"Dr."</c>).</summary>
    [JsonPropertyName("prefix")]
    public string? Prefix { get; set; }

    /// <summary>A name suffix (e.g. <c>"Jr."</c>, <c>"PhD"</c>).</summary>
    [JsonPropertyName("suffix")]
    public string? Suffix { get; set; }

    /// <summary>The attendee's age in years.</summary>
    [JsonPropertyName("age")]
    public int? Age { get; set; }

    /// <summary>The attendee's job title.</summary>
    [JsonPropertyName("job_title")]
    public string? JobTitle { get; set; }

    /// <summary>The attendee's employer or company name.</summary>
    [JsonPropertyName("company")]
    public string? Company { get; set; }

    /// <summary>The attendee's personal website URL.</summary>
    [JsonPropertyName("website")]
    public string? Website { get; set; }

    /// <summary>The attendee's blog URL.</summary>
    [JsonPropertyName("blog")]
    public string? Blog { get; set; }

    /// <summary>The attendee's self-reported gender.</summary>
    [JsonPropertyName("gender")]
    public string? Gender { get; set; }

    /// <summary>The attendee's birth date as an ISO 8601 date string.</summary>
    [JsonPropertyName("birth_date")]
    public string? BirthDate { get; set; }

    /// <summary>The attendee's mobile phone number.</summary>
    [JsonPropertyName("cell_phone")]
    public string? CellPhone { get; set; }

    /// <summary>The attendee's work phone number.</summary>
    [JsonPropertyName("work_phone")]
    public string? WorkPhone { get; set; }
}
