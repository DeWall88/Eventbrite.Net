using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.Options;

namespace Eventbrite.Helpers;

internal sealed class EventbriteTransientRetryHandler : DelegatingHandler
{
    private const int MaxRetries = 2;
    private readonly IOptionsMonitor<EventbriteOptions> _optionsMonitor;

    public EventbriteTransientRetryHandler(IOptionsMonitor<EventbriteOptions> optionsMonitor)
    {
        _optionsMonitor = optionsMonitor;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!_optionsMonitor.CurrentValue.RETRY_ENABLED)
        {
            using var singleRequest = await CloneRequestAsync(request, cancellationToken);
            return await base.SendAsync(singleRequest, cancellationToken);
        }

        for (var attempt = 0; ; attempt++)
        {
            using var retryRequest = await CloneRequestAsync(request, cancellationToken);

            try
            {
                var response = await base.SendAsync(retryRequest, cancellationToken);

                if (attempt >= MaxRetries || !ShouldRetry(response, request.Method))
                {
                    return response;
                }

                var delay = GetDelay(response.Headers.RetryAfter, attempt);
                response.Dispose();
                await Task.Delay(delay, cancellationToken);
            }
            catch (HttpRequestException) when (attempt < MaxRetries && IsRetryableMethod(request.Method))
            {
                await Task.Delay(GetDelay(null, attempt), cancellationToken);
            }
            catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested && attempt < MaxRetries && IsRetryableMethod(request.Method))
            {
                await Task.Delay(GetDelay(null, attempt), cancellationToken);
            }
        }
    }

    private static bool ShouldRetry(HttpResponseMessage response, HttpMethod method)
    {
        if (!IsRetryableMethod(method))
        {
            return false;
        }

        return response.StatusCode == HttpStatusCode.TooManyRequests
            || response.StatusCode == HttpStatusCode.RequestTimeout
            || response.StatusCode == HttpStatusCode.InternalServerError
            || response.StatusCode == HttpStatusCode.BadGateway
            || response.StatusCode == HttpStatusCode.ServiceUnavailable
            || response.StatusCode == HttpStatusCode.GatewayTimeout;
    }

    private static bool IsRetryableMethod(HttpMethod method)
        => method == HttpMethod.Get
            || method == HttpMethod.Head
            || method == HttpMethod.Options
            || method == HttpMethod.Delete;

    private static TimeSpan GetDelay(RetryConditionHeaderValue? retryAfter, int attempt)
    {
        if (retryAfter?.Delta is { } delta && delta > TimeSpan.Zero)
        {
            return delta;
        }

        if (retryAfter?.Date is { } date)
        {
            var until = date - DateTimeOffset.UtcNow;
            if (until > TimeSpan.Zero)
            {
                return until;
            }
        }

        var seconds = Math.Min(4, (int)Math.Pow(2, attempt));
        return TimeSpan.FromSeconds(seconds);
    }

    private static async Task<HttpRequestMessage> CloneRequestAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri)
        {
            Version = request.Version,
            VersionPolicy = request.VersionPolicy
        };

        foreach (var header in request.Headers)
        {
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        if (request.Content is not null)
        {
            var bytes = await request.Content.ReadAsByteArrayAsync(cancellationToken);
            var content = new ByteArrayContent(bytes);

            foreach (var header in request.Content.Headers)
            {
                content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            clone.Content = content;
        }

        return clone;
    }
}
