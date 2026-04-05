using Eventbrite.Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Eventbrite.Net.Tests;

public class EventbriteOptionsValidationTests
{
    [Fact]
    public async Task PrivateMode_MissingPrivateToken_FailsOnStart()
    {
        using var host = BuildHost(
            new Dictionary<string, string?>
            {
                ["Eventbrite:API_BASE_URL"] = "https://www.eventbriteapi.com/v3/"
            },
            isExternallyAuthenticated: false);

        var ex = await Assert.ThrowsAsync<OptionsValidationException>(() => host.StartAsync());
        Assert.Contains(nameof(EventbriteOptions.PRIVATE_TOKEN), ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExternalMode_MissingRequiredOAuthKeys_FailsOnStart()
    {
        using var host = BuildHost(
            new Dictionary<string, string?>
            {
                ["Eventbrite:API_BASE_URL"] = "https://www.eventbriteapi.com/v3/"
            },
            isExternallyAuthenticated: true);

        var ex = await Assert.ThrowsAsync<OptionsValidationException>(() => host.StartAsync());
        Assert.Contains(nameof(EventbriteOptions.API_KEY), ex.Message, StringComparison.Ordinal);
        Assert.Contains(nameof(EventbriteOptions.CLIENT_SECRET), ex.Message, StringComparison.Ordinal);
        Assert.Contains(nameof(EventbriteOptions.REDIRECT_URI), ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task PrivateMode_InvalidApiBaseUrl_FailsOnStart()
    {
        using var host = BuildHost(
            new Dictionary<string, string?>
            {
                ["Eventbrite:API_BASE_URL"] = "not-a-valid-uri",
                ["Eventbrite:PRIVATE_TOKEN"] = "private-token"
            },
            isExternallyAuthenticated: false);

        var ex = await Assert.ThrowsAsync<OptionsValidationException>(() => host.StartAsync());
        Assert.Contains(nameof(EventbriteOptions.API_BASE_URL), ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExternalMode_InvalidRedirectUri_FailsOnStart()
    {
        using var host = BuildHost(
            new Dictionary<string, string?>
            {
                ["Eventbrite:API_BASE_URL"] = "https://www.eventbriteapi.com/v3/",
                ["Eventbrite:API_KEY"] = "api-key",
                ["Eventbrite:CLIENT_SECRET"] = "client-secret",
                ["Eventbrite:REDIRECT_URI"] = "not-a-valid-uri"
            },
            isExternallyAuthenticated: true);

        var ex = await Assert.ThrowsAsync<OptionsValidationException>(() => host.StartAsync());
        Assert.Contains(nameof(EventbriteOptions.REDIRECT_URI), ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task PrivateMode_WithRequiredValues_StartsSuccessfully()
    {
        using var host = BuildHost(
            new Dictionary<string, string?>
            {
                ["Eventbrite:API_BASE_URL"] = "https://www.eventbriteapi.com/v3/",
                ["Eventbrite:PRIVATE_TOKEN"] = "private-token"
            },
            isExternallyAuthenticated: false);

        await host.StartAsync();
        await host.StopAsync();
    }

    [Fact]
    public async Task ExternalMode_WithRequiredValues_StartsSuccessfully()
    {
        using var host = BuildHost(
            new Dictionary<string, string?>
            {
                ["Eventbrite:API_BASE_URL"] = "https://www.eventbriteapi.com/v3/",
                ["Eventbrite:API_KEY"] = "api-key",
                ["Eventbrite:CLIENT_SECRET"] = "client-secret",
                ["Eventbrite:REDIRECT_URI"] = "https://localhost/signin-eventbrite"
            },
            isExternallyAuthenticated: true);

        await host.StartAsync();
        await host.StopAsync();
    }

    private static IHost BuildHost(Dictionary<string, string?> values, bool isExternallyAuthenticated)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();

        return new HostBuilder()
            .ConfigureServices(services =>
            {
                services.AddEventbriteIntegration(configuration, isExternallyAuthenticated);
            })
            .Build();
    }
}
