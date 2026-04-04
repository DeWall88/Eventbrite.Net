using Eventbrite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http;

namespace Eventbrite.Helpers;

/// <summary>
/// Extension methods for <see cref="WebApplication"/> that register the Eventbrite
/// OAuth flow and diagnostic Minimal API endpoints.
/// </summary>
public static class EventbriteEndpointRouteBuilderExtensions
{
    /// <summary>
    /// Maps all Eventbrite Minimal API endpoints onto the application:
    /// <list type="bullet">
    ///   <item><description><c>GET /eventbrite/auth/start</c> — begins the OAuth 2.0 authorization-code flow by redirecting to Eventbrite.</description></item>
    ///   <item><description><c>GET /eventbrite/auth/callback</c> — handles the Eventbrite redirect, exchanges the authorization code for tokens, and optionally forwards to <see cref="EventbriteOptions.FrontendRedirectUri"/>.</description></item>
    ///   <item><description><c>GET /eventbrite/auth/status</c> — returns the stored token's connection state and expiry.</description></item>
    ///   <item><description><c>GET /eventbrite/getMe</c> — returns the authenticated user's Eventbrite profile.</description></item>
    ///   <item><description><c>GET /eventbrite/myOrganisations</c> — returns the authenticated user's organizations.</description></item>
    /// </list>
    /// </summary>
    /// <param name="app">The <see cref="WebApplication"/> to register endpoints on.</param>
    /// <returns>The same <see cref="WebApplication"/> instance for chaining.</returns>
    public static WebApplication MapEventbriteEndpoints(this WebApplication app)
    {
        var groupAuth = app.MapGroup("/eventbrite/auth")
            .WithTags("Eventbrite Auth");
        var group = app.MapGroup("/eventbrite")
            .WithTags("Eventbrite");

        groupAuth.MapGet("/start", async ([FromServices] IExternalAuthenticatedService eventbriteService, CancellationToken cancellationToken) =>
        {
            var redirectUri = await eventbriteService.CreateAuthorizationUriAsync(cancellationToken);
            return Results.Redirect(redirectUri.ToString());
        });

        groupAuth.MapGet("/callback", async (
            string? code,
            string? state,
            string? error,
            string? error_description,
            [FromServices] IExternalAuthenticatedService eventbriteService,
            [FromServices] IOptionsMonitor<EventbriteOptions> options,
            CancellationToken cancellationToken) =>
        {
            if (!string.IsNullOrWhiteSpace(error))
            {
                return Results.Problem(detail: error_description ?? error, title: "Eventbrite authorization failed");
            }

            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(state))
            {
                return Results.BadRequest(new { message = "Missing authorization code or state." });
            }

            await eventbriteService.CompleteAuthorizationAsync(code, state, cancellationToken);

            if (!string.IsNullOrWhiteSpace(options.CurrentValue.FrontendRedirectUri))
            {
                return Results.Redirect(options.CurrentValue.FrontendRedirectUri);
            }

            return Results.Ok(new { message = "Eventbrite connected successfully." });
        });

        groupAuth.MapGet("/status", async ([FromServices] IExternalAuthenticatedService eventbriteService, CancellationToken cancellationToken) =>
        {
            var token = await eventbriteService.GetCurrentTokenAsync(cancellationToken);
            return Results.Ok(new
            {
                connected = token is not null,
                expiresAtUtc = token?.ExpiresAtUtc,
                scope = token?.Scope
            });
        });

        group.MapGet("/getMe", async ([FromServices] IPrivateAuthenticatedService eventbriteService, CancellationToken cancellationToken) =>
        {
            var me = await eventbriteService.GetMyProfileAsync(cancellationToken);
            return Results.Ok(me);
        });
        group.MapGet("/myOrganisations", async ([FromServices] IPrivateAuthenticatedService eventbriteService, CancellationToken cancellationToken) =>
        {
            var me = await eventbriteService.GetMyProfileAsync(cancellationToken);
            if (me is null)
            {
                return Results.Unauthorized();
            }
            var organisations = await eventbriteService.GetMyOrganizationsAsync(cancellationToken);
            return Results.Ok(organisations);
        });

        return app;
    }
}
