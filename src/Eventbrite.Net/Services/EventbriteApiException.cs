using Eventbrite.Models;
using System.Net;

namespace Eventbrite.Services;

/// <summary>
/// Represents a failed Eventbrite API call with HTTP and API-level diagnostics.
/// </summary>
public sealed class EventbriteApiException : Exception
{
    /// <summary>The HTTP status code returned by Eventbrite.</summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>The request path or URL that failed.</summary>
    public string RequestPath { get; }

    /// <summary>The parsed Eventbrite error payload when available.</summary>
    public EventbriteError? EventbriteError { get; }

    /// <summary>The raw response body when available.</summary>
    public string? ResponseBody { get; }

    internal EventbriteApiException(
        HttpStatusCode statusCode,
        string requestPath,
        EventbriteError? eventbriteError,
        string? responseBody,
        Exception? innerException = null)
        : base(CreateMessage(statusCode, requestPath, eventbriteError), innerException)
    {
        StatusCode = statusCode;
        RequestPath = requestPath;
        EventbriteError = eventbriteError;
        ResponseBody = responseBody;
    }

    private static string CreateMessage(HttpStatusCode statusCode, string requestPath, EventbriteError? eventbriteError)
    {
        var code = eventbriteError?.ErrorCode;
        var description = eventbriteError?.ErrorDescription;

        if (!string.IsNullOrWhiteSpace(code) || !string.IsNullOrWhiteSpace(description))
        {
            return $"Eventbrite API request failed ({(int)statusCode} {statusCode}) for '{requestPath}'. Error: {code}. Description: {description}";
        }

        return $"Eventbrite API request failed ({(int)statusCode} {statusCode}) for '{requestPath}'.";
    }
}
