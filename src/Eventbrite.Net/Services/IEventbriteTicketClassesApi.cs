using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Ticket class endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteTicketClassesApi
{
    /// <summary>Returns a single ticket class for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="ticketClassId">The unique identifier of the ticket class.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="TicketClass"/>, or <see langword="null"/> if not found.</returns>
    Task<TicketClass?> GetTicketClassAsync(string eventId, string ticketClassId, CancellationToken cancellationToken = default);

    /// <summary>Creates a new ticket class for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body describing the ticket class to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="TicketClass"/>, or <see langword="null"/>.</returns>
    Task<TicketClass?> CreateTicketClassAsync(string eventId, CreateTicketClassRequest request, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing ticket class for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="ticketClassId">The unique identifier of the ticket class.</param>
    /// <param name="request">The request body containing updated ticket class fields.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="TicketClass"/>, or <see langword="null"/>.</returns>
    Task<TicketClass?> UpdateTicketClassAsync(string eventId, string ticketClassId, UpdateTicketClassRequest request, CancellationToken cancellationToken = default);

    /// <summary>Creates a new ticket class for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body describing the ticket class to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="TicketClass"/>, or <see langword="null"/>.</returns>
    [Obsolete("Use the overload that accepts CreateTicketClassRequest.")]
    Task<TicketClass?> CreateTicketClassAsync(string eventId, TicketClass request, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing ticket class for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="ticketClassId">The unique identifier of the ticket class.</param>
    /// <param name="request">The request body containing updated ticket class fields.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="TicketClass"/>, or <see langword="null"/>.</returns>
    [Obsolete("Use the overload that accepts UpdateTicketClassRequest.")]
    Task<TicketClass?> UpdateTicketClassAsync(string eventId, string ticketClassId, TicketClass request, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of all ticket classes for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="TicketClassListResponse"/> containing the page of ticket classes, or <see langword="null"/>.</returns>
    Task<TicketClassListResponse?> ListTicketClassesByEventAsync(string eventId, string? continuation = null, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of ticket classes that are currently on sale for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="TicketClassListResponse"/> containing the page of on-sale ticket classes, or <see langword="null"/>.</returns>
    Task<TicketClassListResponse?> ListTicketClassesForSaleAsync(string eventId, string? continuation = null, CancellationToken cancellationToken = default);
}
