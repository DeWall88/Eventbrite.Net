using Eventbrite.Repositories;
using Eventbrite.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Eventbrite.Helpers;

/// <summary>
/// Extension methods for <see cref="IServiceCollection"/> that register all Eventbrite
/// integration services, options, and repositories.
/// </summary>
public static class EventbriteServiceCollectionExtensions
{
    private static readonly TimeSpan DefaultHttpTimeout = TimeSpan.FromSeconds(100);
    private const string DefaultUserAgent = "Eventbrite.Net/0.x (+https://github.com/DeWall88/Eventbrite.Net)";

    /// <summary>
    /// Registers core Eventbrite services — options, memory cache, token store, and state store —
    /// then delegates to either <see cref="AddEventbriteExternalAuthenticatedIntegration"/> or
    /// <see cref="AddEventbritePrivateAuthenticatedIntegration"/> based on <paramref name="isExternallyAuthenticated"/>.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    /// <param name="configuration">The application configuration used to bind <see cref="EventbriteOptions"/>.</param>
    /// <param name="isExternallyAuthenticated">
    /// When <see langword="true"/>, registers the OAuth 2.0 authorization-code flow client (<see cref="IExternalAuthenticatedService"/>);
    /// when <see langword="false"/> (default), registers the private-token client (<see cref="IPrivateAuthenticatedService"/>).
    /// </param>
    /// <returns>The same <see cref="IServiceCollection"/> instance for chaining.</returns>
    public static IServiceCollection AddEventbriteIntegration(this IServiceCollection services, IConfiguration configuration, bool isExternallyAuthenticated = false)
    {
        services.AddMemoryCache();
        services.AddTransient<EventbriteTransientRetryHandler>();
        services.AddSingleton<IEventbriteTokenStore, InMemoryEventbriteTokenStore>();
        services.AddSingleton<IEventbriteStateStore, MemoryEventbriteStateStore>();

        return isExternallyAuthenticated
            ? services.AddEventbriteExternalAuthenticatedIntegration(configuration)
            : services.AddEventbritePrivateAuthenticatedIntegration(configuration);
    }

    /// <summary>
    /// Registers a named <see cref="HttpClient"/> for <see cref="IPrivateAuthenticatedService"/>, 
    /// pre-configured with the Eventbrite base address and a <c>Bearer</c> authorization header
    /// derived from <see cref="EventbriteOptions.PRIVATE_TOKEN"/>.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    /// <param name="configuration">The application configuration used to bind <see cref="EventbriteOptions"/>.</param>
    /// <returns>The same <see cref="IServiceCollection"/> instance for chaining.</returns>
    public static IServiceCollection AddEventbritePrivateAuthenticatedIntegration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddEventbriteOptions(configuration, isExternallyAuthenticated: false);

        services.AddHttpClient<IPrivateAuthenticatedService, PrivateAuthenticatedService>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptionsMonitor<EventbriteOptions>>().CurrentValue;
            ConfigureHttpClientDefaults(client, options);
            client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", "Bearer " + options.PRIVATE_TOKEN);
        })
        .AddHttpMessageHandler<EventbriteTransientRetryHandler>();

        return services;
    }

    /// <summary>
    /// Registers a named <see cref="HttpClient"/> for <see cref="IExternalAuthenticatedService"/>, 
    /// pre-configured with the Eventbrite base address. Token injection is handled at request time
    /// by <see cref="ExternalAuthenticatedService"/>.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    /// <param name="configuration">The application configuration used to bind <see cref="EventbriteOptions"/>.</param>
    /// <returns>The same <see cref="IServiceCollection"/> instance for chaining.</returns>
    public static IServiceCollection AddEventbriteExternalAuthenticatedIntegration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddEventbriteOptions(configuration, isExternallyAuthenticated: true);

        services.AddHttpClient<IExternalAuthenticatedService, ExternalAuthenticatedService>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptionsMonitor<EventbriteOptions>>().CurrentValue;
            ConfigureHttpClientDefaults(client, options);
        })
        .AddHttpMessageHandler<EventbriteTransientRetryHandler>();

        return services;
    }

    /// <summary>
    /// Replaces the default in-memory token store with the distributed-cache implementation.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to update.</param>
    /// <returns>The same <see cref="IServiceCollection"/> instance for chaining.</returns>
    public static IServiceCollection UseDistributedEventbriteTokenStore(this IServiceCollection services)
    {
        services.Replace(ServiceDescriptor.Singleton<IEventbriteTokenStore, DistributedCacheEventbriteTokenStore>());
        return services;
    }

    /// <summary>
    /// Replaces the default in-memory OAuth state store with the distributed-cache implementation.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to update.</param>
    /// <returns>The same <see cref="IServiceCollection"/> instance for chaining.</returns>
    public static IServiceCollection UseDistributedEventbriteStateStore(this IServiceCollection services)
    {
        services.Replace(ServiceDescriptor.Singleton<IEventbriteStateStore, DistributedCacheEventbriteStateStore>());
        return services;
    }

    /// <summary>
    /// Replaces both default in-memory Eventbrite stores with distributed-cache implementations.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to update.</param>
    /// <returns>The same <see cref="IServiceCollection"/> instance for chaining.</returns>
    public static IServiceCollection UseDistributedEventbriteStores(this IServiceCollection services)
    {
        services.UseDistributedEventbriteTokenStore();
        services.UseDistributedEventbriteStateStore();
        return services;
    }

    private static IServiceCollection AddEventbriteOptions(this IServiceCollection services, IConfiguration configuration, bool isExternallyAuthenticated)
    {
        services.AddSingleton<IValidateOptions<EventbriteOptions>>(_ => new EventbriteOptionsValidator(isExternallyAuthenticated));
        services.AddOptions<EventbriteOptions>()
            .Bind(configuration.GetSection(EventbriteOptions.SectionName))
            .ValidateOnStart();

        return services;
    }

    private static void ConfigureHttpClientDefaults(HttpClient client, EventbriteOptions options)
    {
        client.BaseAddress = new Uri(options.API_BASE_URL, UriKind.Absolute);
        client.Timeout = DefaultHttpTimeout;
        client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", DefaultUserAgent);
    }
}
