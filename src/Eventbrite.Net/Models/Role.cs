using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents an organizational role that defines a named set of permissions
/// assignable to members within an Eventbrite organization.
/// </summary>
public record Role
{
    /// <summary>The unique identifier of this role.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The human-readable name of this role (e.g. <c>Admin</c>, <c>Organizer</c>).</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>A description of the access this role grants to its members.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>The unique identifier of the organization this role belongs to.</summary>
    [JsonPropertyName("organization_id")]
    public string? OrganizationId { get; set; }

    /// <summary>The list of permission keys granted by this role.</summary>
    [JsonPropertyName("permissions")]
    public string[]? Permissions { get; set; }

    /// <summary>
    /// <see langword="true"/> if this role is system-defined and cannot be modified or deleted.
    /// </summary>
    [JsonPropertyName("immutable")]
    public bool? Immutable { get; set; }

    /// <summary>
    /// <see langword="true"/> if members holding this role are permitted to grant it to others.
    /// </summary>
    [JsonPropertyName("grantable")]
    public bool? Grantable { get; set; }

    /// <summary>
    /// <see langword="true"/> if this role can be deleted by an organization administrator.
    /// </summary>
    [JsonPropertyName("deletable")]
    public bool? Deletable { get; set; }

    /// <summary>
    /// The category of permissions this role covers
    /// (e.g. <c>admin</c>, <c>reporting</c>).
    /// </summary>
    [JsonPropertyName("permission_type")]
    public string? PermissionType { get; set; }
}
