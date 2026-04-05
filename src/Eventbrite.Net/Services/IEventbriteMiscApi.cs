using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Miscellaneous endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteMiscApi
{
    /// <summary>Returns the long-form description of an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="MultipartText"/> containing the HTML and plain-text description, or <see langword="null"/>.</returns>
    Task<MultipartText?> GetEventDescriptionAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Returns the series definition for a recurring event series.</summary>
    /// <param name="seriesId">The unique identifier of the event series.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="EventSeriesDate"/> for the series, or <see langword="null"/> if not found.</returns>
    Task<EventSeriesDate?> GetEventSeriesAsync(string seriesId, CancellationToken cancellationToken = default);

    /// <summary>Creates a schedule for a recurring event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">An object containing the schedule parameters.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task CreateEventScheduleAsync(string eventId, object request, CancellationToken cancellationToken = default);

    /// <summary>Returns the payout balance for a specific event within an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The raw JSON response string as returned by the Eventbrite API, or <see langword="null"/>.</returns>
    Task<string?> GetBalanceAsync(string organizationId, string eventId, CancellationToken cancellationToken = default);

    /// <summary>Returns seat maps belonging to an organization, optionally filtered by venue.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="venueId">Optional unique identifier of a venue to filter seat maps by.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An array of <see cref="SeatMap"/> objects, or <see langword="null"/>.</returns>
    Task<SeatMap[]?> ListSeatMapsByOrganizationAsync(string organizationId, string? venueId = null, CancellationToken cancellationToken = default);

    /// <summary>Creates a seat map for a specific event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body describing the seat map to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="SeatMap"/>, or <see langword="null"/>.</returns>
    Task<SeatMap?> CreateSeatMapForEventAsync(string eventId, SeatMap request, CancellationToken cancellationToken = default);

    /// <summary>Returns text overrides for an organization, optionally scoped by locale or event.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="locale">Optional BCP 47 locale code to filter overrides by (e.g. <c>en_US</c>).</param>
    /// <param name="eventId">Optional unique identifier of a specific event to scope overrides to.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The raw JSON response string as returned by the Eventbrite API, or <see langword="null"/>.</returns>
    Task<string?> GetTextOverridesAsync(string organizationId, string? locale = null, string? eventId = null, CancellationToken cancellationToken = default);

    /// <summary>Creates or replaces text overrides for an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="request">An object containing the text override definitions.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The raw JSON response string as returned by the Eventbrite API, or <see langword="null"/>.</returns>
    Task<string?> CreateTextOverridesAsync(string organizationId, object request, CancellationToken cancellationToken = default);
}
