using Eventbrite.Helpers;

namespace Eventbrite.Services;

/// <summary>
/// Extends <see cref="IEventbriteApiService"/> with OAuth 2.0 authorization-code flow methods
/// and a low-level HTTP helper for callers that need to issue custom authenticated requests.
/// </summary>
public interface IExternalAuthenticatedService : IEventbriteApiService
{
    /// <summary>
    /// Builds the Eventbrite OAuth 2.0 authorization URI that the user should be redirected to
    /// in order to grant access.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The absolute <see cref="Uri"/> of the Eventbrite authorization endpoint with all required query parameters.</returns>
    Task<Uri> CreateAuthorizationUriAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Exchanges the authorization code returned by the OAuth callback for an access token
    /// and persists the resulting token set.
    /// </summary>
    /// <param name="code">The authorization code received from the Eventbrite OAuth callback.</param>
    /// <param name="state">The state value returned by the callback, used to prevent CSRF attacks.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task CompleteAuthorizationAsync(string code, string state, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the currently stored OAuth token set, if any.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The persisted <see cref="EventbriteTokenSet"/>, or <see langword="null"/> if no token has been obtained yet.</returns>
    Task<EventbriteTokenSet?> GetCurrentTokenAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends an authenticated HTTP request with an optional JSON body and deserializes the response.
    /// Use this method when you need to issue a request type not covered by the domain interface.
    /// </summary>
    /// <typeparam name="TRequest">The type of the request body.</typeparam>
    /// <typeparam name="TResponse">The type to deserialize the response into.</typeparam>
    /// <param name="method">The HTTP method to use.</param>
    /// <param name="path">The relative path to the Eventbrite API endpoint.</param>
    /// <param name="request">The optional request body; pass <see langword="null"/> for requests without a body.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The deserialized <typeparamref name="TResponse"/>, or <see langword="null"/> if the response has no content.</returns>
    Task<TResponse?> SendJsonAsync<TRequest, TResponse>(HttpMethod method, string path, TRequest? request = default, CancellationToken cancellationToken = default);
}
