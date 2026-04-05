using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Organization member and role endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteOrganizationMembersRolesApi
{
    /// <summary>Returns all members of an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An array of <see cref="OrganizationMember"/> objects, or <see langword="null"/>.</returns>
    Task<OrganizationMember[]?> ListOrganizationMembersAsync(string organizationId, CancellationToken cancellationToken = default);

    /// <summary>Returns all roles defined within an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An array of <see cref="Role"/> objects, or <see langword="null"/>.</returns>
    Task<Role[]?> ListOrganizationRolesAsync(string organizationId, CancellationToken cancellationToken = default);
}
