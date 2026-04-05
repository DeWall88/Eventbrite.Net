using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Display and ticket-buyer settings endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteDisplaySettingsApi
{
    /// <summary>Returns the display settings for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="DisplaySettings"/>, or <see langword="null"/> if not found.</returns>
    Task<DisplaySettings?> GetDisplaySettingsAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Updates the display settings for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body containing updated display settings.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="DisplaySettings"/>, or <see langword="null"/>.</returns>
    Task<DisplaySettings?> UpdateDisplaySettingsAsync(string eventId, DisplaySettings request, CancellationToken cancellationToken = default);

    /// <summary>Returns the ticket buyer settings for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="TicketBuyerSettings"/>, or <see langword="null"/> if not found.</returns>
    Task<TicketBuyerSettings?> GetTicketBuyerSettingsAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Updates the ticket buyer settings for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body containing updated ticket buyer settings.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="TicketBuyerSettings"/>, or <see langword="null"/>.</returns>
    Task<TicketBuyerSettings?> UpdateTicketBuyerSettingsAsync(string eventId, TicketBuyerSettings request, CancellationToken cancellationToken = default);
}
