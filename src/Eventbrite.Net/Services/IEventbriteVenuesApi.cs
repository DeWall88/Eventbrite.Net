using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Venue endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteVenuesApi
{
    /// <summary>Returns a single venue by its unique identifier.</summary>
    /// <param name="venueId">The unique identifier of the venue.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Venue"/>, or <see langword="null"/> if not found.</returns>
    Task<Venue?> GetVenueAsync(string venueId, CancellationToken cancellationToken = default);

    /// <summary>Creates a new venue under an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="request">The request body describing the venue to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="Venue"/>, or <see langword="null"/>.</returns>
    Task<Venue?> CreateVenueAsync(string organizationId, Venue request, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing venue.</summary>
    /// <param name="venueId">The unique identifier of the venue.</param>
    /// <param name="request">The request body containing updated venue fields.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="Venue"/>, or <see langword="null"/>.</returns>
    Task<Venue?> UpdateVenueAsync(string venueId, Venue request, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of venues belonging to an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="VenueListResponse"/> containing the page of venues, or <see langword="null"/>.</returns>
    Task<VenueListResponse?> ListVenuesByOrganizationAsync(string organizationId, string? continuation = null, CancellationToken cancellationToken = default);
}
