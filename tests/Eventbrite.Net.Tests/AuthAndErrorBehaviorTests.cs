using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Eventbrite.Helpers;
using Eventbrite.Services;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Http;

namespace Eventbrite.Net.Tests;

public class AuthAndErrorBehaviorTests
{
    [Fact]
    public async Task PrivateIntegration_SendsBearerTokenOnRequests()
    {
        var handler = new RecordingHandler(_ =>
            JsonResponse(HttpStatusCode.OK, "{\"id\":\"user-1\"}"));

        using var host = BuildHost(
            new Dictionary<string, string?>
            {
                ["Eventbrite:API_BASE_URL"] = "https://api.local/v3/",
                ["Eventbrite:PRIVATE_TOKEN"] = "private-token",
                ["Eventbrite:RETRY_ENABLED"] = "false"
            },
            isExternallyAuthenticated: false,
            handler);

        var service = host.Services.GetRequiredService<IPrivateAuthenticatedService>();
        _ = await service.GetMyProfileAsync();

        var request = Assert.Single(handler.CapturedRequests);
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal("/v3/users/me/", request.PathAndQuery);
        Assert.Equal("Bearer", request.AuthorizationScheme);
        Assert.Equal("private-token", request.AuthorizationParameter);
    }

    [Fact]
    public async Task PrivateService_ErrorPayload_ThrowsEventbriteApiExceptionWithParsedDetails()
    {
        var handler = new RecordingHandler(_ => new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = new StringContent(
                "{\"error\":\"ARGUMENTS_ERROR\",\"error_description\":\"Invalid query\",\"status_code\":400}",
                Encoding.UTF8,
                "application/json")
        });

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.local/v3/", UriKind.Absolute)
        };

        var service = new PrivateAuthenticatedService(httpClient);

        var ex = await Assert.ThrowsAsync<EventbriteApiException>(() => service.GetMyProfileAsync());
        Assert.Equal(HttpStatusCode.BadRequest, ex.StatusCode);
        Assert.Equal("users/me/", ex.RequestPath);
        Assert.NotNull(ex.EventbriteError);
        Assert.Equal("ARGUMENTS_ERROR", ex.EventbriteError!.ErrorCode);
        Assert.Equal("Invalid query", ex.EventbriteError.ErrorDescription);
        Assert.Contains("ARGUMENTS_ERROR", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExternalIntegration_RefreshesExpiredToken_AndPersistsUpdatedToken()
    {
        var handler = new RecordingHandler(request =>
        {
            if (request.RequestUri is null)
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }

            if (request.RequestUri.AbsoluteUri.StartsWith("https://auth.local/oauth/token", StringComparison.OrdinalIgnoreCase))
            {
                var formBody = request.Content is null
                    ? string.Empty
                    : request.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                if (formBody.Contains("grant_type=authorization_code", StringComparison.Ordinal))
                {
                    return JsonResponse(HttpStatusCode.OK,
                        "{\"access_token\":\"access-initial\",\"refresh_token\":\"refresh-initial\",\"expires_in\":0,\"token_type\":\"Bearer\"}");
                }

                if (formBody.Contains("grant_type=refresh_token", StringComparison.Ordinal))
                {
                    return JsonResponse(HttpStatusCode.OK,
                        "{\"access_token\":\"access-refreshed\",\"refresh_token\":\"refresh-updated\",\"expires_in\":3600,\"token_type\":\"Bearer\"}");
                }

                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }

            if (request.RequestUri.AbsolutePath.EndsWith("/users/me/", StringComparison.Ordinal))
            {
                return JsonResponse(HttpStatusCode.OK, "{\"id\":\"user-1\"}");
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        });

        using var host = BuildHost(
            new Dictionary<string, string?>
            {
                ["Eventbrite:API_BASE_URL"] = "https://api.local/v3/",
                ["Eventbrite:API_KEY"] = "api-key",
                ["Eventbrite:CLIENT_SECRET"] = "client-secret",
                ["Eventbrite:REDIRECT_URI"] = "https://localhost/signin-eventbrite",
                ["Eventbrite:AUTHORIZATION_ENDPOINT"] = "https://auth.local/oauth/authorize",
                ["Eventbrite:TOKEN_ENDPOINT"] = "https://auth.local/oauth/token",
                ["Eventbrite:RETRY_ENABLED"] = "false"
            },
            isExternallyAuthenticated: true,
            handler);

        var service = host.Services.GetRequiredService<IExternalAuthenticatedService>();

        var authUri = await service.CreateAuthorizationUriAsync();
        var query = QueryHelpers.ParseQuery(authUri.Query);
        var state = Assert.Single(query["state"]);

        await service.CompleteAuthorizationAsync("code-123", state);

        var tokenAfterAuth = await service.GetCurrentTokenAsync();
        Assert.NotNull(tokenAfterAuth);
        Assert.Equal("access-initial", tokenAfterAuth!.AccessToken);
        Assert.Equal("refresh-initial", tokenAfterAuth.RefreshToken);

        _ = await service.GetMyProfileAsync();

        var tokenAfterRefresh = await service.GetCurrentTokenAsync();
        Assert.NotNull(tokenAfterRefresh);
        Assert.Equal("access-refreshed", tokenAfterRefresh!.AccessToken);
        Assert.Equal("refresh-updated", tokenAfterRefresh.RefreshToken);

        var tokenPosts = handler.CapturedRequests
            .Where(r => r.PathAndQuery.StartsWith("/oauth/token", StringComparison.Ordinal))
            .ToArray();

        Assert.Equal(2, tokenPosts.Length);

        var apiRequest = handler.CapturedRequests.FirstOrDefault(r => r.PathAndQuery.EndsWith("/users/me/", StringComparison.Ordinal));
        Assert.NotNull(apiRequest);
        Assert.Equal("Bearer", apiRequest!.AuthorizationScheme);
        Assert.Equal("access-refreshed", apiRequest.AuthorizationParameter);
    }

    [Fact]
    public async Task ExternalIntegration_StateValue_IsSingleUse()
    {
        var handler = new RecordingHandler(request =>
        {
            if (request.RequestUri?.AbsoluteUri.StartsWith("https://auth.local/oauth/token", StringComparison.OrdinalIgnoreCase) == true)
            {
                return JsonResponse(HttpStatusCode.OK,
                    "{\"access_token\":\"access-initial\",\"refresh_token\":\"refresh-initial\",\"expires_in\":3600,\"token_type\":\"Bearer\"}");
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        });

        using var host = BuildHost(
            new Dictionary<string, string?>
            {
                ["Eventbrite:API_BASE_URL"] = "https://api.local/v3/",
                ["Eventbrite:API_KEY"] = "api-key",
                ["Eventbrite:CLIENT_SECRET"] = "client-secret",
                ["Eventbrite:REDIRECT_URI"] = "https://localhost/signin-eventbrite",
                ["Eventbrite:AUTHORIZATION_ENDPOINT"] = "https://auth.local/oauth/authorize",
                ["Eventbrite:TOKEN_ENDPOINT"] = "https://auth.local/oauth/token",
                ["Eventbrite:RETRY_ENABLED"] = "false"
            },
            isExternallyAuthenticated: true,
            handler);

        var service = host.Services.GetRequiredService<IExternalAuthenticatedService>();

        var authUri = await service.CreateAuthorizationUriAsync();
        var state = Assert.Single(QueryHelpers.ParseQuery(authUri.Query)["state"]);

        await service.CompleteAuthorizationAsync("code-123", state);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => service.CompleteAuthorizationAsync("code-456", state));
        Assert.Contains("Invalid or expired Eventbrite state value", ex.Message, StringComparison.Ordinal);
    }

    private static IHost BuildHost(
        Dictionary<string, string?> values,
        bool isExternallyAuthenticated,
        HttpMessageHandler primaryHandler)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();

        return new HostBuilder()
            .ConfigureServices(services =>
            {
                services.AddSingleton<IHttpMessageHandlerBuilderFilter>(
                    _ => new PrimaryHandlerOverrideFilter(primaryHandler));

                services.AddEventbriteIntegration(configuration, isExternallyAuthenticated);
            })
            .Build();
    }

    private static HttpResponseMessage JsonResponse(HttpStatusCode statusCode, string json)
        => new(statusCode)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

    private sealed class PrimaryHandlerOverrideFilter : IHttpMessageHandlerBuilderFilter
    {
        private readonly HttpMessageHandler _primaryHandler;

        public PrimaryHandlerOverrideFilter(HttpMessageHandler primaryHandler)
        {
            _primaryHandler = primaryHandler;
        }

        public Action<HttpMessageHandlerBuilder> Configure(Action<HttpMessageHandlerBuilder> next)
            => builder =>
            {
                next(builder);
                builder.PrimaryHandler = _primaryHandler;
            };
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;
        private readonly ConcurrentQueue<CapturedRequest> _captured = new();

        public RecordingHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        {
            _responder = responder;
        }

        public IReadOnlyList<CapturedRequest> CapturedRequests => _captured.ToArray();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);

            _captured.Enqueue(new CapturedRequest(
                request.Method,
                request.RequestUri?.PathAndQuery ?? string.Empty,
                request.Headers.Authorization?.Scheme,
                request.Headers.Authorization?.Parameter,
                body));

            return _responder(request);
        }
    }

    private sealed record CapturedRequest(
        HttpMethod Method,
        string PathAndQuery,
        string? AuthorizationScheme,
        string? AuthorizationParameter,
        string? Body);
}
