using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Event team endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteTeamsApi
{
    /// <summary>Returns all teams for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="TeamListResponse"/> containing the teams, or <see langword="null"/>.</returns>
    Task<TeamListResponse?> ListTeamsByEventAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Returns a single team for an event by its unique identifier.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="teamId">The unique identifier of the team.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="EventTeam"/>, or <see langword="null"/> if not found.</returns>
    Task<EventTeam?> GetTeamByIdAsync(string eventId, string teamId, CancellationToken cancellationToken = default);

    /// <summary>Returns all attendees belonging to a specific team.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="teamId">The unique identifier of the team.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="AttendeeListResponse"/> containing the team's attendees, or <see langword="null"/>.</returns>
    Task<AttendeeListResponse?> ListAttendeesByTeamAsync(string eventId, string teamId, CancellationToken cancellationToken = default);

    /// <summary>Creates a new team for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body describing the team to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="EventTeam"/>, or <see langword="null"/>.</returns>
    Task<EventTeam?> CreateTeamAsync(string eventId, EventTeam request, CancellationToken cancellationToken = default);

    /// <summary>Verifies whether a supplied password matches a team's password.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="teamId">The unique identifier of the team.</param>
    /// <param name="password">The password to verify.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns><see langword="true"/> if the password is correct; <see langword="false"/> otherwise.</returns>
    Task<bool> VerifyTeamPasswordAsync(string eventId, string teamId, string password, CancellationToken cancellationToken = default);

    /// <summary>Searches for teams within an event by name or keyword.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="term">The search term to filter teams by.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="TeamListResponse"/> containing matching teams, or <see langword="null"/>.</returns>
    Task<TeamListResponse?> SearchTeamsAsync(string eventId, string term, CancellationToken cancellationToken = default);
}
