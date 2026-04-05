using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Ticket group endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteTicketGroupsApi
{
    /// <summary>Returns a single ticket group by its unique identifier.</summary>
    /// <param name="ticketGroupId">The unique identifier of the ticket group.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="TicketGroup"/>, or <see langword="null"/> if not found.</returns>
    Task<TicketGroup?> GetTicketGroupAsync(string ticketGroupId, CancellationToken cancellationToken = default);

    /// <summary>Creates a new ticket group under an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="request">The request body describing the ticket group to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="TicketGroup"/>, or <see langword="null"/>.</returns>
    Task<TicketGroup?> CreateTicketGroupAsync(string organizationId, TicketGroup request, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing ticket group.</summary>
    /// <param name="ticketGroupId">The unique identifier of the ticket group.</param>
    /// <param name="request">The request body containing updated ticket group fields.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="TicketGroup"/>, or <see langword="null"/>.</returns>
    Task<TicketGroup?> UpdateTicketGroupAsync(string ticketGroupId, TicketGroup request, CancellationToken cancellationToken = default);

    /// <summary>Adds a ticket class from an event to a ticket group.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="ticketClassId">The unique identifier of the ticket class to add.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task AddTicketClassToGroupAsync(string organizationId, string eventId, string ticketClassId, CancellationToken cancellationToken = default);

    /// <summary>Returns all ticket groups belonging to an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An array of <see cref="TicketGroup"/> objects, or <see langword="null"/>.</returns>
    Task<TicketGroup[]?> ListTicketGroupsByOrganizationAsync(string organizationId, CancellationToken cancellationToken = default);

    /// <summary>Permanently deletes a ticket group.</summary>
    /// <param name="ticketGroupId">The unique identifier of the ticket group.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task DeleteTicketGroupAsync(string ticketGroupId, CancellationToken cancellationToken = default);
}
