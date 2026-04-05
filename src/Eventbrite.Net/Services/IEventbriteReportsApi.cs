namespace Eventbrite.Services;

/// <summary>
/// Reporting endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteReportsApi
{
    /// <summary>Returns a sales report for an organization, optionally scoped to a single event.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="eventId">Optional unique identifier of a specific event to scope the report to.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The raw JSON response string as returned by the Eventbrite API, or <see langword="null"/>.</returns>
    Task<string?> GetSalesReportAsync(string organizationId, string? eventId = null, CancellationToken cancellationToken = default);

    /// <summary>Returns an attendee report for an organization, optionally scoped to a single event.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="eventId">Optional unique identifier of a specific event to scope the report to.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The raw JSON response string as returned by the Eventbrite API, or <see langword="null"/>.</returns>
    Task<string?> GetAttendeeReportAsync(string organizationId, string? eventId = null, CancellationToken cancellationToken = default);
}
