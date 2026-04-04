namespace Eventbrite.Helpers;

/// <summary>
/// An immutable snapshot of an Eventbrite OAuth 2.0 token set, including the access token,
/// optional refresh token, expiry time, token type, and granted scopes.
/// </summary>
/// <param name="AccessToken">The bearer access token used to authenticate API requests.</param>
/// <param name="RefreshToken">The refresh token used to obtain a new access token without re-authorization, or <see langword="null"/> if none was issued.</param>
/// <param name="ExpiresAtUtc">The UTC instant at which the access token expires.</param>
/// <param name="TokenType">The token type string (typically <c>"Bearer"</c>), or <see langword="null"/> if not specified.</param>
/// <param name="Scope">A space-delimited string of OAuth 2.0 scopes granted, or <see langword="null"/> if not specified.</param>
public sealed record EventbriteTokenSet(
    string AccessToken,
    string? RefreshToken,
    DateTimeOffset ExpiresAtUtc,
    string? TokenType,
    string? Scope)
{
    /// <summary>
    /// Returns <see langword="true"/> if the access token has expired or will expire within the given skew window.
    /// </summary>
    /// <param name="skew">
    /// How far ahead of the actual expiry to consider the token as expiring soon.
    /// Defaults to 2 minutes when <see langword="null"/>.
    /// </param>
    /// <returns><see langword="true"/> if the token is expiring within <paramref name="skew"/>; <see langword="false"/> otherwise.</returns>
    public bool IsExpiringSoon(TimeSpan? skew = null)
        => ExpiresAtUtc <= DateTimeOffset.UtcNow.Add(skew ?? TimeSpan.FromMinutes(2));
}
