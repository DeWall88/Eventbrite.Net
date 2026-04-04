using Eventbrite.Helpers;

namespace Eventbrite.Repositories;

/// <summary>
/// Defines persistent storage for an Eventbrite OAuth token set,
/// allowing the token to be read, replaced, and deleted across requests.
/// </summary>
internal interface IEventbriteTokenStore
{
    /// <summary>Returns the currently stored token set, or <see langword="null"/> if none has been saved yet.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The stored <see cref="EventbriteTokenSet"/>, or <see langword="null"/>.</returns>
    Task<EventbriteTokenSet?> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>Persists the supplied token set, replacing any previously stored value.</summary>
    /// <param name="tokenSet">The <see cref="EventbriteTokenSet"/> to store.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task SetAsync(EventbriteTokenSet tokenSet, CancellationToken cancellationToken = default);

    /// <summary>Removes the stored token set so that subsequent calls to <see cref="GetAsync"/> return <see langword="null"/>.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task ClearAsync(CancellationToken cancellationToken = default);
}
