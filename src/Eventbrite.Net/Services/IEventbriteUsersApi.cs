using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// User and organization profile endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteUsersApi
{
    /// <summary>Returns the profile of the currently authenticated user.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The authenticated user's <see cref="User"/> profile, or <see langword="null"/> if not found.</returns>
    Task<User?> GetMyProfileAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the profile of a user by their unique identifier.</summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="User"/> profile, or <see langword="null"/> if not found.</returns>
    Task<User?> GetUserByIdAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>Returns all organizations the authenticated user belongs to.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="OrganizationListResponse"/> containing the user's organizations, or <see langword="null"/>.</returns>
    Task<OrganizationListResponse?> GetMyOrganizationsAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns all organizations a specific user belongs to.</summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="OrganizationListResponse"/> containing the user's organizations, or <see langword="null"/>.</returns>
    Task<OrganizationListResponse?> GetOrganizationsByUserIdAsync(string userId, CancellationToken cancellationToken = default);
}
