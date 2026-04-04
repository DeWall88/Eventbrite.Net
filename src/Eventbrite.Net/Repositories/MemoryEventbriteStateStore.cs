using System.Net.Http.Json;
using System.Security.Cryptography;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Caching.Memory;

namespace Eventbrite.Repositories;

/// <summary>
/// <see cref="IMemoryCache"/>-backed implementation of <see cref="IEventbriteStateStore"/>.
/// State values expire automatically after 10 minutes and are consumed (removed) on first validation,
/// making them single-use CSRF tokens.
/// </summary>
internal sealed class MemoryEventbriteStateStore : IEventbriteStateStore
{
    private const string StatePrefix = "eventbrite-oauth-state:";
    private static readonly TimeSpan StateLifetime = TimeSpan.FromMinutes(10);
    private readonly IMemoryCache _memoryCache;

    /// <param name="memoryCache">The shared <see cref="IMemoryCache"/> used to store state values.</param>
    public MemoryEventbriteStateStore(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
    }

    /// <inheritdoc/>
    public Task<string> CreateAsync(CancellationToken cancellationToken = default)
    {
        var state = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        _memoryCache.Set(StatePrefix + state, true, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = StateLifetime
        });

        return Task.FromResult(state);
    }

    /// <inheritdoc/>
    public Task<bool> ValidateAsync(string state, CancellationToken cancellationToken = default)
    {
        var key = StatePrefix + state;
        var isValid = _memoryCache.TryGetValue(key, out _);
        _memoryCache.Remove(key);
        return Task.FromResult(isValid);
    }
}
