using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents an error response returned by the Eventbrite API, containing
/// a machine-readable error code, a human-readable description, and the HTTP
/// status code associated with the failure.
/// </summary>
public record EventbriteError
{
    /// <summary>
    /// The machine-readable error code returned by the API
    /// (e.g. <c>NOT_FOUND</c>, <c>ARGUMENTS_ERROR</c>).
    /// </summary>
    [JsonPropertyName("error")]
    public string? ErrorCode { get; set; }

    /// <summary>A human-readable description of the error.</summary>
    [JsonPropertyName("error_description")]
    public string? ErrorDescription { get; set; }

    /// <summary>The HTTP status code associated with this error response.</summary>
    [JsonPropertyName("status_code")]
    public int? StatusCode { get; set; }
}
