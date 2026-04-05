using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Attendee-focused endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteAttendeesApi
{
    /// <summary>Returns a single attendee for an event by their unique identifier.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="attendeeId">The unique identifier of the attendee.</param>
    /// <param name="expansions">Optional expansion keys to embed related sub-objects inline in the response.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Attendee"/>, or <see langword="null"/> if not found.</returns>
    Task<Attendee?> GetAttendeeByIdAsync(string eventId, string attendeeId, string[]? expansions = null, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of attendees for a specific event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="pageSize">Maximum number of results per page.</param>
    /// <param name="expansions">Optional expansion keys to embed related sub-objects inline in the response.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="AttendeeListResponse"/> containing the page of attendees, or <see langword="null"/>.</returns>
    Task<AttendeeListResponse?> ListAttendeesByEventAsync(string eventId, string? continuation = null, int? pageSize = null, string[]? expansions = null, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of attendees across all events of an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="pageSize">Maximum number of results per page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="AttendeeListResponse"/> containing the page of attendees, or <see langword="null"/>.</returns>
    Task<AttendeeListResponse?> ListAttendeesByOrganizationAsync(string organizationId, string? continuation = null, int? pageSize = null, CancellationToken cancellationToken = default);
}
