using Eventbrite.Models;
using System.Net.Http.Json;

namespace Eventbrite.Services;

/// <summary>
/// Eventbrite API client that authenticates every request with a private OAuth token
/// supplied via the <see cref="HttpClient"/> base address and default request headers
/// configured by <c>IHttpClientFactory</c>.
/// </summary>
public class PrivateAuthenticatedService : EventbriteApiServiceBase, IPrivateAuthenticatedService
{
    private readonly HttpClient _httpClient;

    /// <param name="httpClient">
    /// The named <see cref="HttpClient"/> pre-configured with the Eventbrite base address
    /// and a <c>Bearer</c> authorization header for the private token.
    /// </param>
    public PrivateAuthenticatedService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc/>
    protected override async Task<T> GetAsync<T>(string path, CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync(path, cancellationToken);
        return (await response.Content.ReadFromJsonAsync<T>(cancellationToken))!;
    }

    /// <inheritdoc/>
    protected override async Task<TResponse> PostAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken cancellationToken)
    {
        var response = await _httpClient.PostAsJsonAsync(path, body, cancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<TResponse>(cancellationToken))!;
    }

    /// <inheritdoc/>
    protected override async Task DeleteAsync(string path, CancellationToken cancellationToken)
    {
        var response = await _httpClient.DeleteAsync(path, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
