using Eventbrite.Helpers;

namespace Eventbrite.Repositories;

/// <summary>
/// Thread-safe, in-memory implementation of <see cref="IEventbriteTokenStore"/>.
/// Suitable for single-server deployments; token is lost when the process restarts.
/// </summary>
internal sealed class InMemoryEventbriteTokenStore : IEventbriteTokenStore
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private EventbriteTokenSet? _current;

    /// <inheritdoc/>
    public async Task<EventbriteTokenSet?> GetAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            return _current;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc/>
    public async Task SetAsync(EventbriteTokenSet tokenSet, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            _current = tokenSet;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc/>
    public async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            _current = null;
        }
        finally
        {
            _gate.Release();
        }
    }
}
