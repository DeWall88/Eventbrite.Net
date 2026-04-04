namespace Eventbrite.Repositories;

/// <summary>
/// Defines short-lived storage for OAuth 2.0 CSRF state values used during
/// the Eventbrite authorization-code flow to prevent cross-site request forgery.
/// </summary>
internal interface IEventbriteStateStore
{
    /// <summary>Generates and persists a new opaque state value for use in an authorization request.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The newly created state string to include in the authorization URI.</returns>
    Task<string> CreateAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates that the given state value was previously issued by <see cref="CreateAsync"/>
    /// and has not already been consumed or expired.
    /// </summary>
    /// <param name="state">The state value returned by Eventbrite in the authorization callback.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns><see langword="true"/> if the state is valid and unused; <see langword="false"/> otherwise.</returns>
    Task<bool> ValidateAsync(string state, CancellationToken cancellationToken = default);
}
