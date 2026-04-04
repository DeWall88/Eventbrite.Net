namespace Eventbrite.Helpers;

/// <summary>
/// Configuration options for the Eventbrite integration, bound from the
/// <c>Eventbrite</c> section of application settings.
/// </summary>
public sealed class EventbriteOptions
{
    /// <summary>The configuration section key used when binding these options (<c>"Eventbrite"</c>).</summary>
    public const string SectionName = "Eventbrite";

    /// <summary>The Eventbrite OAuth application client ID (API key).</summary>
    public string? API_KEY { get; set; }

    /// <summary>The Eventbrite OAuth application client secret.</summary>
    public string? CLIENT_SECRET { get; set; }

    /// <summary>
    /// A long-lived private OAuth token used as a fallback when no OAuth token is stored.
    /// Set via user secrets and never commit to source control.
    /// </summary>
    public string? PRIVATE_TOKEN { get; set; }

    /// <summary>A public token for read-only unauthenticated API calls (currently unused).</summary>
    public string? PUBLIC_TOKEN { get; set; }

    /// <summary>The base URL of the Eventbrite REST API. Defaults to <c>https://www.eventbriteapi.com/v3/</c>.</summary>
    public string API_BASE_URL { get; set; } = "https://www.eventbriteapi.com/v3/";

    /// <summary>The Eventbrite OAuth 2.0 authorization endpoint. Defaults to <c>https://www.eventbrite.com/oauth/authorize</c>.</summary>
    public string AUTHORIZATION_ENDPOINT { get; set; } = "https://www.eventbrite.com/oauth/authorize";

    /// <summary>The Eventbrite OAuth 2.0 token endpoint used for code exchange and token refresh. Defaults to <c>https://www.eventbrite.com/oauth/token</c>.</summary>
    public string TOKEN_ENDPOINT { get; set; } = "https://www.eventbrite.com/oauth/token";

    /// <summary>The absolute URI Eventbrite redirects to after the user authorizes the application.</summary>
    public string REDIRECT_URI { get; set; } = string.Empty;

    /// <summary>
    /// Optional URI to redirect the browser to after the server-side authorization callback completes.
    /// When <see langword="null"/> the callback response is returned directly.
    /// </summary>
    public string? FrontendRedirectUri { get; set; }

    /// <summary>
    /// Enables transient retry handling for Eventbrite HTTP calls.
    /// Defaults to <see langword="true"/>.
    /// </summary>
    public bool RETRY_ENABLED { get; set; } = true;

    /// <summary>
    /// OAuth 2.0 scopes to request during authorization.
    /// Each entry is a scope string; they are joined with a space character before being sent to Eventbrite.
    /// Defaults to an empty array (no explicit scopes requested).
    /// </summary>
    public string[] Scopes { get; set; } = [];
}
