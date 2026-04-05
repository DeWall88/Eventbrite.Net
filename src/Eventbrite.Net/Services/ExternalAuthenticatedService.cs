using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Eventbrite.Helpers;
using Eventbrite.Models;
using Eventbrite.Repositories;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Eventbrite.Services;

/// <summary>
/// Eventbrite API client that authenticates every request using OAuth 2.0 tokens
/// obtained via the authorization-code flow. Falls back to a private token from
/// <see cref="EventbriteOptions.PRIVATE_TOKEN"/> when no OAuth token is stored.
/// </summary>
internal sealed class ExternalAuthenticatedService : EventbriteApiServiceBase, IExternalAuthenticatedService
{
    private static readonly TimeSpan RefreshSkew = TimeSpan.FromMinutes(2);
    private readonly HttpClient _httpClient;
    private readonly IOptionsMonitor<EventbriteOptions> _optionsMonitor;
    private readonly IEventbriteTokenStore _tokenStore;
    private readonly IEventbriteStateStore _stateStore;
    private readonly ILogger<ExternalAuthenticatedService> _logger;

    /// <param name="httpClient">The <see cref="HttpClient"/> used for all Eventbrite API and token-exchange requests.</param>
    /// <param name="optionsMonitor">Live snapshot of <see cref="EventbriteOptions"/> from configuration.</param>
    /// <param name="tokenStore">Persistent store for the OAuth token set.</param>
    /// <param name="stateStore">Short-lived store for OAuth CSRF state values.</param>
    /// <param name="logger">Logger for token-refresh and diagnostic messages.</param>
    public ExternalAuthenticatedService(
        HttpClient httpClient,
        IOptionsMonitor<EventbriteOptions> optionsMonitor,
        IEventbriteTokenStore tokenStore,
        IEventbriteStateStore stateStore,
        ILogger<ExternalAuthenticatedService> logger)
    {
        _httpClient = httpClient;
        _optionsMonitor = optionsMonitor;
        _tokenStore = tokenStore;
        _stateStore = stateStore;
        _logger = logger;
    }

    #region Authentication

    /// <inheritdoc/>
    public async Task<Uri> CreateAuthorizationUriAsync(CancellationToken cancellationToken = default)
    {
        var options = GetValidatedOptions();
        var state = await _stateStore.CreateAsync(cancellationToken);

        var queryParameters = new Dictionary<string, string?>
        {
            ["response_type"] = "code",
            ["client_id"] = options.API_KEY,
            ["redirect_uri"] = options.REDIRECT_URI,
            ["state"] = state
        };

        if (options.Scopes.Length > 0)
        {
            queryParameters["scope"] = string.Join(' ', options.Scopes);
        }

        var authorizationUrl = QueryHelpers.AddQueryString(options.AUTHORIZATION_ENDPOINT, queryParameters);
        return new Uri(authorizationUrl, UriKind.Absolute);
    }

    /// <inheritdoc/>
    public async Task CompleteAuthorizationAsync(string code, string state, CancellationToken cancellationToken = default)
    {
        var options = GetValidatedOptions();

        if (!await _stateStore.ValidateAsync(state, cancellationToken))
        {
            throw new InvalidOperationException("Invalid or expired Eventbrite state value.");
        }

        var token = await ExchangeCodeForTokenAsync(code, options, cancellationToken);
        await _tokenStore.SetAsync(token, cancellationToken);
    }

    private async Task<HttpResponseMessage> SendWithAuthorizationAsync(Func<string, HttpRequestMessage> requestFactory, CancellationToken cancellationToken)
    {
        var token = await GetValidAccessTokenAsync(cancellationToken);

        var response = await SendOnceAsync(requestFactory(token.AccessToken), cancellationToken);
        if (response.StatusCode != System.Net.HttpStatusCode.Unauthorized || string.IsNullOrWhiteSpace(token.RefreshToken))
        {
            return response;
        }

        response.Dispose();

        _logger.LogInformation("Refreshing Eventbrite access token after authorization failure.");
        token = await RefreshTokenAsync(token.RefreshToken, cancellationToken);

        return await SendOnceAsync(requestFactory(token.AccessToken), cancellationToken);
    }

    #endregion

    /// <inheritdoc/>
    public Task<EventbriteTokenSet?> GetCurrentTokenAsync(CancellationToken cancellationToken = default)
        => _tokenStore.GetAsync(cancellationToken);

    /// <inheritdoc/>
    protected override Task<T> GetAsync<T>(string path, CancellationToken cancellationToken)
    {
        var result =  SendJsonAsync<object, T>(HttpMethod.Get, path, null, cancellationToken);
        return result!;
    }

    /// <inheritdoc/>
    protected override Task<TResponse> PostAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken cancellationToken)
    {
        var result =  SendJsonAsync<TRequest, TResponse>(HttpMethod.Post, path, body, cancellationToken);
        return result!;
    }

    /// <inheritdoc/>
    protected override async Task DeleteAsync(string path, CancellationToken cancellationToken)
    {
        await SendJsonAsync<object, object>(HttpMethod.Delete, path, null, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<TResponse?> SendJsonAsync<TRequest, TResponse>(HttpMethod method, string path, TRequest? request = default, CancellationToken cancellationToken = default)
    {
        var response = await SendWithAuthorizationAsync(accessToken => CreateJsonRequest(method, path, request, accessToken), cancellationToken);
        await EnsureSuccessOrThrowAsync(response, path, cancellationToken);

        if (response.Content.Headers.ContentLength is 0)
        {
            return default;
        }

        await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        return await JsonSerializer.DeserializeAsync<TResponse>(responseStream, cancellationToken: cancellationToken);
    }

    private async Task<HttpResponseMessage> SendOnceAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using (request)
        {
            return await _httpClient.SendAsync(request, cancellationToken);
        }
    }

    private async Task<EventbriteTokenSet> GetValidAccessTokenAsync(CancellationToken cancellationToken)
    {
        var token = await _tokenStore.GetAsync(cancellationToken)
            ?? CreateTokenFromPrivateToken();

        if (token is null)
        {
            throw new InvalidOperationException("Eventbrite is not connected. Configure Eventbrite:PrivateToken in user secrets or call /auth/eventbrite/start first.");
        }

        if (!token.IsExpiringSoon(RefreshSkew))
        {
            return token;
        }

        if (string.IsNullOrWhiteSpace(token.RefreshToken))
        {
            throw new InvalidOperationException("Eventbrite access token is expired and no refresh token is available.");
        }

        return await RefreshTokenAsync(token.RefreshToken, cancellationToken);
    }

    private EventbriteTokenSet? CreateTokenFromPrivateToken()
    {
        var options = _optionsMonitor.CurrentValue;

        if (string.IsNullOrWhiteSpace(options.PRIVATE_TOKEN))
        {
            return null;
        }

        return new EventbriteTokenSet(
            options.PRIVATE_TOKEN,
            RefreshToken: null,
            ExpiresAtUtc: DateTimeOffset.MaxValue,
            TokenType: "Bearer",
            Scope: null);
    }

    private async Task<EventbriteTokenSet> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var options = GetValidatedOptions();

        var response = await _httpClient.PostAsync(options.TOKEN_ENDPOINT, new FormUrlEncodedContent(new Dictionary<string, string?>
        {
            ["grant_type"] = "refresh_token",
            ["client_id"] = options.API_KEY,
            ["client_secret"] = options.CLIENT_SECRET,
            ["refresh_token"] = refreshToken
        }), cancellationToken);

        await EnsureSuccessOrThrowAsync(response, options.TOKEN_ENDPOINT, cancellationToken);

        var tokenResponse = await ReadTokenResponseAsync(response, cancellationToken);
        var tokenSet = tokenResponse.ToTokenSet();

        await _tokenStore.SetAsync(tokenSet, cancellationToken);
        return tokenSet;
    }

    private async Task<EventbriteTokenSet> ExchangeCodeForTokenAsync(string code, EventbriteOptions options, CancellationToken cancellationToken)
    {
        var response = await _httpClient.PostAsync(options.TOKEN_ENDPOINT, new FormUrlEncodedContent(new Dictionary<string, string?>
        {
            ["grant_type"] = "authorization_code",
            ["client_id"] = options.API_KEY,
            ["client_secret"] = options.CLIENT_SECRET,
            ["code"] = code,
            ["redirect_uri"] = options.REDIRECT_URI
        }), cancellationToken);

        await EnsureSuccessOrThrowAsync(response, options.TOKEN_ENDPOINT, cancellationToken);

        var tokenResponse = await ReadTokenResponseAsync(response, cancellationToken);
        return tokenResponse.ToTokenSet();
    }

    private async Task<EventbriteTokenResponse> ReadTokenResponseAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var tokenResponse = await response.Content.ReadFromJsonAsync<EventbriteTokenResponse>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("Eventbrite returned an empty token response.");

        if (string.IsNullOrWhiteSpace(tokenResponse.AccessToken))
        {
            throw new InvalidOperationException("Eventbrite returned a token response without an access token.");
        }

        return tokenResponse;
    }

    private HttpRequestMessage CreateJsonRequest<TRequest>(HttpMethod method, string path, TRequest? request, string accessToken)
    {
        var requestMessage = new HttpRequestMessage(method, path);
        requestMessage.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        if (request is not null && method != HttpMethod.Get && method != HttpMethod.Head)
        {
            requestMessage.Content = JsonContent.Create(request);
        }

        return requestMessage;
    }

    private EventbriteOptions GetValidatedOptions()
    {
        var options = _optionsMonitor.CurrentValue;

        if (string.IsNullOrWhiteSpace(options.API_KEY))
        {
            throw new InvalidOperationException("Eventbrite API_KEY is not configured.");
        }

        if (string.IsNullOrWhiteSpace(options.CLIENT_SECRET))
        {
            throw new InvalidOperationException("Eventbrite CLIENT_SECRET is not configured.");
        }

        if (string.IsNullOrWhiteSpace(options.REDIRECT_URI))
        {
            throw new InvalidOperationException("Eventbrite REDIRECT_URI is not configured.");
        }

        if (!Uri.TryCreate(options.AUTHORIZATION_ENDPOINT, UriKind.Absolute, out _))
        {
            throw new InvalidOperationException("Eventbrite AUTHORIZATION_ENDPOINT must be an absolute URI.");
        }

        if (!Uri.TryCreate(options.TOKEN_ENDPOINT, UriKind.Absolute, out _))
        {
            throw new InvalidOperationException("Eventbrite TOKEN_ENDPOINT must be an absolute URI.");
        }

        if (!Uri.TryCreate(options.API_BASE_URL, UriKind.Absolute, out _))
        {
            throw new InvalidOperationException("Eventbrite API_BASE_URL must be an absolute URI.");
        }

        return options;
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

    private sealed class EventbriteTokenResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonPropertyName("refresh_token")]
        public string? RefreshToken { get; set; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("token_type")]
        public string? TokenType { get; set; }

        [JsonPropertyName("scope")]
        public string? Scope { get; set; }

        public EventbriteTokenSet ToTokenSet()
            => new(AccessToken, RefreshToken, DateTimeOffset.UtcNow.AddSeconds(Math.Max(ExpiresIn, 0)), TokenType, Scope);
    }
}
