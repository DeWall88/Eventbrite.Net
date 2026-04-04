using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents a member of an Eventbrite organization, pairing a user profile
/// with the role that defines their permissions within the organization.
/// </summary>
public record OrganizationMember
{
    /// <summary>The user profile of this organization member.</summary>
    [JsonPropertyName("profile")]
    public User? Profile { get; set; }

    /// <summary>The role assigned to this member within the organization.</summary>
    [JsonPropertyName("role")]
    public Role? Role { get; set; }
}
