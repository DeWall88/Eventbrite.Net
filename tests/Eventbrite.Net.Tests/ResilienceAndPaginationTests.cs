using System.Collections.Concurrent;
using System.Net;
using System.Text;
using Eventbrite.Helpers;
using Eventbrite.Models;
using Eventbrite.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Http;

namespace Eventbrite.Net.Tests;

public class ResilienceAndPaginationTests
{
    [Fact]
    public async Task PrivateIntegration_RetriesTransientGet_AndEventuallySucceeds()
    {
        var callCount = 0;

        var handler = new RecordingHandler(request =>
        {
            if (request.RequestUri?.AbsolutePath.EndsWith("/users/me/", StringComparison.Ordinal) == true)
            {
                callCount++;

                if (callCount == 1)
                {
                    return JsonResponse(HttpStatusCode.InternalServerError,
                        "{\"error\":\"INTERNAL_ERROR\",\"error_description\":\"try again\",\"status_code\":500}");
                }

                return JsonResponse(HttpStatusCode.OK, "{\"id\":\"user-1\"}");
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        });

        using var host = BuildPrivateHost(handler);
        var service = host.Services.GetRequiredService<IPrivateAuthenticatedService>();

        var user = await service.GetMyProfileAsync();

        Assert.NotNull(user);
        Assert.Equal("user-1", user!.Id);
        Assert.Equal(2, callCount);
    }

    [Fact]
    public async Task PrivateIntegration_DoesNotRetryPost_WhenServerReturnsTransientFailure()
    {
        var callCount = 0;

        var handler = new RecordingHandler(request =>
        {
            if (request.RequestUri?.AbsolutePath.EndsWith("/organizations/org-1/events/", StringComparison.Ordinal) == true)
            {
                callCount++;
                return JsonResponse(HttpStatusCode.InternalServerError,
                    "{\"error\":\"INTERNAL_ERROR\",\"error_description\":\"try again\",\"status_code\":500}");
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        });

        using var host = BuildPrivateHost(handler);
        var service = host.Services.GetRequiredService<IPrivateAuthenticatedService>();

        var ex = await Assert.ThrowsAsync<EventbriteApiException>(
            () => service.CreateEventAsync("org-1", new CreateEventRequest()));

        Assert.Equal(HttpStatusCode.InternalServerError, ex.StatusCode);
        Assert.Equal(1, callCount);
    }

    [Fact]
    public async Task PaginationHelper_ListAllOrdersByOrganization_FollowsContinuationTokens()
    {
        var handler = new RecordingHandler(request =>
        {
            var pathAndQuery = request.RequestUri?.PathAndQuery ?? string.Empty;

            if (pathAndQuery == "/v3/organizations/org-1/orders/")
            {
                return JsonResponse(HttpStatusCode.OK,
                    """
                    {
                      "orders": [ { "id": "order-1" } ],
                      "pagination": {
                        "object_count": 2,
                        "continuation": "token-2",
                        "has_more_items": true
                      }
                    }
                    """);
            }

            if (pathAndQuery == "/v3/organizations/org-1/orders/?continuation=token-2")
            {
                return JsonResponse(HttpStatusCode.OK,
                    """
                    {
                      "orders": [ { "id": "order-2" } ],
                      "pagination": {
                        "object_count": 2,
                        "continuation": null,
                        "has_more_items": false
                      }
                    }
                    """);
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        });

        using var host = BuildPrivateHost(handler);
        var service = host.Services.GetRequiredService<IPrivateAuthenticatedService>();

        var collected = new List<Order>();

        await foreach (var order in service.ListAllOrdersByOrganizationAsync("org-1"))
        {
            collected.Add(order);
        }

        Assert.Equal(2, collected.Count);
        Assert.Equal("order-1", collected[0].Id);
        Assert.Equal("order-2", collected[1].Id);

        var orderRequests = handler.CapturedRequests
            .Where(r => r.PathAndQuery.StartsWith("/v3/organizations/org-1/orders/", StringComparison.Ordinal))
            .ToArray();

        Assert.Equal(2, orderRequests.Length);
        Assert.Equal("/v3/organizations/org-1/orders/", orderRequests[0].PathAndQuery);
        Assert.Equal("/v3/organizations/org-1/orders/?continuation=token-2", orderRequests[1].PathAndQuery);
    }

    private static IHost BuildPrivateHost(HttpMessageHandler primaryHandler)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Eventbrite:API_BASE_URL"] = "https://api.local/v3/",
                ["Eventbrite:PRIVATE_TOKEN"] = "private-token",
                ["Eventbrite:RETRY_ENABLED"] = "true"
            })
            .Build();

        return new HostBuilder()
            .ConfigureServices(services =>
            {
                services.AddSingleton<IHttpMessageHandlerBuilderFilter>(
                    _ => new PrimaryHandlerOverrideFilter(primaryHandler));

                services.AddEventbriteIntegration(configuration, isExternallyAuthenticated: false);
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
                body));

            return _responder(request);
        }
    }

    private sealed record CapturedRequest(HttpMethod Method, string PathAndQuery, string? Body);
}
