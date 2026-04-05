using System.Text.Json;
using Eventbrite.Helpers;
using Microsoft.Extensions.Caching.Distributed;

namespace Eventbrite.Repositories;

/// <summary>
/// <see cref="IDistributedCache"/>-backed implementation of <see cref="IEventbriteTokenStore"/>.
/// Suitable for multi-instance deployments where OAuth tokens must survive process restarts.
/// </summary>
internal sealed class DistributedCacheEventbriteTokenStore : IEventbriteTokenStore
{
    private const string TokenKey = "eventbrite-oauth-token";
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly IDistributedCache _distributedCache;

    /// <param name="distributedCache">The distributed cache used to persist token data.</param>
    public DistributedCacheEventbriteTokenStore(IDistributedCache distributedCache)
    {
        _distributedCache = distributedCache;
    }

    /// <inheritdoc/>
    public async Task<EventbriteTokenSet?> GetAsync(CancellationToken cancellationToken = default)
    {
        var payload = await _distributedCache.GetStringAsync(TokenKey, cancellationToken);
        if (string.IsNullOrWhiteSpace(payload))
        {
            return null;
        }

        return JsonSerializer.Deserialize<EventbriteTokenSet>(payload, SerializerOptions);
    }

    /// <inheritdoc/>
    public async Task SetAsync(EventbriteTokenSet tokenSet, CancellationToken cancellationToken = default)
    {
        var payload = JsonSerializer.Serialize(tokenSet, SerializerOptions);

        var cacheOptions = new DistributedCacheEntryOptions();
        if (tokenSet.ExpiresAtUtc > DateTimeOffset.UtcNow && tokenSet.ExpiresAtUtc < DateTimeOffset.UtcNow.AddYears(20))
        {
            cacheOptions.AbsoluteExpiration = tokenSet.ExpiresAtUtc;
        }

        await _distributedCache.SetStringAsync(TokenKey, payload, cacheOptions, cancellationToken);
    }

    /// <inheritdoc/>
    public Task ClearAsync(CancellationToken cancellationToken = default)
        => _distributedCache.RemoveAsync(TokenKey, cancellationToken);
}
