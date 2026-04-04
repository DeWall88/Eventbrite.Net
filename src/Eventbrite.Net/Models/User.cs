using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents an Eventbrite user profile as returned by the <c>/users/me/</c>
/// and <c>/users/{id}/</c> endpoints.
/// </summary>
public record User
{
    /// <summary>The unique Eventbrite identifier for this user.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The user's full display name.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The user's first name.</summary>
    [JsonPropertyName("first_name")]
    public string? FirstName { get; set; }

    /// <summary>The user's last name.</summary>
    [JsonPropertyName("last_name")]
    public string? LastName { get; set; }

    /// <summary><see langword="true"/> if the user's profile is publicly visible on Eventbrite.</summary>
    [JsonPropertyName("is_public")]
    public bool? IsPublic { get; set; }

    /// <summary>The Eventbrite media identifier for the user's profile image.</summary>
    [JsonPropertyName("image_id")]
    public string? ImageId { get; set; }

    /// <summary>All email addresses associated with this user's account.</summary>
    [JsonPropertyName("emails")]
    public UserEmail[]? Emails { get; set; }
}

/// <summary>
/// An email address entry associated with an Eventbrite user account.
/// </summary>
public record UserEmail
{
    /// <summary>The email address string.</summary>
    [JsonPropertyName("email")]
    public string? Email { get; set; }

    /// <summary><see langword="true"/> if this email address has been verified by the user.</summary>
    [JsonPropertyName("verified")]
    public bool? IsVerified { get; set; }

    /// <summary><see langword="true"/> if this is the user's primary email address.</summary>
    [JsonPropertyName("primary")]
    public bool? IsPrimary { get; set; }
}