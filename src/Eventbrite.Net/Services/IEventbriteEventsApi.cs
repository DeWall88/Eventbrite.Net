using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Event-focused endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteEventsApi
{
    /// <summary>Returns a single event by its unique identifier.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="expansions">Optional expansion keys to embed related sub-objects inline in the response.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Event"/>, or <see langword="null"/> if not found.</returns>
    Task<Event?> GetEventByIdAsync(string eventId, string[]? expansions = null, CancellationToken cancellationToken = default);

    /// <summary>Creates a new event under the specified organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="request">The request body describing the event to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="Event"/>, or <see langword="null"/>.</returns>
    Task<Event?> CreateEventAsync(string organizationId, CreateEventRequest request, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body containing updated event fields.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="Event"/>, or <see langword="null"/>.</returns>
    Task<Event?> UpdateEventAsync(string eventId, UpdateEventRequest request, CancellationToken cancellationToken = default);

    /// <summary>Creates a new event under the specified organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="request">The request body describing the event to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="Event"/>, or <see langword="null"/>.</returns>
    [Obsolete("Use the overload that accepts CreateEventRequest.")]
    Task<Event?> CreateEventAsync(string organizationId, Event request, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body containing updated event fields.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="Event"/>, or <see langword="null"/>.</returns>
    [Obsolete("Use the overload that accepts UpdateEventRequest.")]
    Task<Event?> UpdateEventAsync(string eventId, Event request, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of events belonging to an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="pageSize">Maximum number of results per page.</param>
    /// <param name="expansions">Optional expansion keys to embed related sub-objects inline in the response.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="EventListResponse"/> containing the page of events, or <see langword="null"/>.</returns>
    Task<EventListResponse?> ListEventsByOrganizationAsync(string organizationId, string? continuation = null, int? pageSize = null, string[]? expansions = null, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of events hosted at a specific venue.</summary>
    /// <param name="venueId">The unique identifier of the venue.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="EventListResponse"/> containing the page of events, or <see langword="null"/>.</returns>
    Task<EventListResponse?> ListEventsByVenueAsync(string venueId, string? continuation = null, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of events belonging to a recurring series.</summary>
    /// <param name="seriesId">The unique identifier of the event series.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="EventListResponse"/> containing the page of events, or <see langword="null"/>.</returns>
    Task<EventListResponse?> ListEventsBySeriesAsync(string seriesId, string? continuation = null, CancellationToken cancellationToken = default);

    /// <summary>Publishes a draft event, making it publicly visible.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task PublishEventAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Unpublishes a live event, reverting it to draft status.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task UnpublishEventAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Creates a copy of an existing event.</summary>
    /// <param name="eventId">The unique identifier of the event to copy.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The newly created copy as an <see cref="Event"/>, or <see langword="null"/>.</returns>
    Task<Event?> CopyEventAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Cancels a live event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task CancelEventAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Permanently deletes an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task DeleteEventAsync(string eventId, CancellationToken cancellationToken = default);
}
