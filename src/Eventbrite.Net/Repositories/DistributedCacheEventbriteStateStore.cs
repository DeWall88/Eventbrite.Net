using System.Security.Cryptography;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Caching.Distributed;

namespace Eventbrite.Repositories;

/// <summary>
/// <see cref="IDistributedCache"/>-backed implementation of <see cref="IEventbriteStateStore"/>.
/// State values are short-lived and single-use across all app instances.
/// </summary>
internal sealed class DistributedCacheEventbriteStateStore : IEventbriteStateStore
{
    private const string StatePrefix = "eventbrite-oauth-state:";
    private static readonly TimeSpan StateLifetime = TimeSpan.FromMinutes(10);

    private readonly IDistributedCache _distributedCache;

    /// <param name="distributedCache">The distributed cache used to persist OAuth state values.</param>
    public DistributedCacheEventbriteStateStore(IDistributedCache distributedCache)
    {
        _distributedCache = distributedCache;
    }

    /// <inheritdoc/>
    public async Task<string> CreateAsync(CancellationToken cancellationToken = default)
    {
        var state = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var cacheKey = StatePrefix + state;

        await _distributedCache.SetStringAsync(
            cacheKey,
            "1",
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = StateLifetime },
            cancellationToken);

        return state;
    }

    /// <inheritdoc/>
    public async Task<bool> ValidateAsync(string state, CancellationToken cancellationToken = default)
    {
        var cacheKey = StatePrefix + state;
        var exists = await _distributedCache.GetStringAsync(cacheKey, cancellationToken) is not null;
        await _distributedCache.RemoveAsync(cacheKey, cancellationToken);
        return exists;
    }
}
