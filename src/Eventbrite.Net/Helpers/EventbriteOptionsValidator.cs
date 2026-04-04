using Microsoft.Extensions.Options;

namespace Eventbrite.Helpers;

internal sealed class EventbriteOptionsValidator : IValidateOptions<EventbriteOptions>
{
    private readonly bool _isExternallyAuthenticated;

    public EventbriteOptionsValidator(bool isExternallyAuthenticated)
    {
        _isExternallyAuthenticated = isExternallyAuthenticated;
    }

    public ValidateOptionsResult Validate(string? name, EventbriteOptions options)
    {
        List<string> failures = [];

        ValidateAbsoluteUri(options.API_BASE_URL, nameof(EventbriteOptions.API_BASE_URL), failures);
        ValidateAbsoluteUri(options.AUTHORIZATION_ENDPOINT, nameof(EventbriteOptions.AUTHORIZATION_ENDPOINT), failures);
        ValidateAbsoluteUri(options.TOKEN_ENDPOINT, nameof(EventbriteOptions.TOKEN_ENDPOINT), failures);

        if (!string.IsNullOrWhiteSpace(options.FrontendRedirectUri))
        {
            ValidateAbsoluteUri(options.FrontendRedirectUri, nameof(EventbriteOptions.FrontendRedirectUri), failures);
        }

        if (_isExternallyAuthenticated)
        {
            Require(options.API_KEY, nameof(EventbriteOptions.API_KEY), failures);
            Require(options.CLIENT_SECRET, nameof(EventbriteOptions.CLIENT_SECRET), failures);
            Require(options.REDIRECT_URI, nameof(EventbriteOptions.REDIRECT_URI), failures);
            ValidateAbsoluteUri(options.REDIRECT_URI, nameof(EventbriteOptions.REDIRECT_URI), failures);
        }
        else
        {
            Require(options.PRIVATE_TOKEN, nameof(EventbriteOptions.PRIVATE_TOKEN), failures);

            if (!string.IsNullOrWhiteSpace(options.REDIRECT_URI))
            {
                ValidateAbsoluteUri(options.REDIRECT_URI, nameof(EventbriteOptions.REDIRECT_URI), failures);
            }
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }

    private static void Require(string? value, string keyName, List<string> failures)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            failures.Add($"Eventbrite configuration value '{keyName}' is required.");
        }
    }

    private static void ValidateAbsoluteUri(string? value, string keyName, List<string> failures)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            failures.Add($"Eventbrite configuration value '{keyName}' must be a non-empty absolute URI.");
            return;
        }

        if (!Uri.TryCreate(value, UriKind.Absolute, out _))
        {
            failures.Add($"Eventbrite configuration value '{keyName}' must be an absolute URI.");
        }
    }
}
