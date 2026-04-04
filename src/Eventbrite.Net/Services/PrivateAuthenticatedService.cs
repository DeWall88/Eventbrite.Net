using Eventbrite.Models;
using System.Net.Http.Json;
using System.Text.Json;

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
        await EnsureSuccessOrThrowAsync(response, path, cancellationToken);
        return await ReadJsonOrDefaultAsync<T>(response, cancellationToken);
    }

    /// <inheritdoc/>
    protected override async Task<TResponse> PostAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken cancellationToken)
    {
        var response = await _httpClient.PostAsJsonAsync(path, body, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, path, cancellationToken);
        return await ReadJsonOrDefaultAsync<TResponse>(response, cancellationToken);
    }

    /// <inheritdoc/>
    protected override async Task DeleteAsync(string path, CancellationToken cancellationToken)
    {
        var response = await _httpClient.DeleteAsync(path, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, path, cancellationToken);
    }

    private static async Task<T> ReadJsonOrDefaultAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.Content.Headers.ContentLength is 0)
        {
            return default!;
        }

        var result = await response.Content.ReadFromJsonAsync<T>(cancellationToken);
        return result!;
    }

    private static async Task EnsureSuccessOrThrowAsync(HttpResponseMessage response, string requestPath, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var (eventbriteError, responseBody) = await ReadErrorPayloadAsync(response, cancellationToken);
        throw new EventbriteApiException(response.StatusCode, requestPath, eventbriteError, responseBody);
    }

    private static async Task<(EventbriteError? EventbriteError, string? ResponseBody)> ReadErrorPayloadAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(responseBody))
            {
                return (null, null);
            }

            var eventbriteError = JsonSerializer.Deserialize<EventbriteError>(responseBody);
            return (eventbriteError, responseBody);
        }
        catch
        {
            return (null, null);
        }
    }
}
