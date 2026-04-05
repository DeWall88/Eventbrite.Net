namespace Eventbrite.Services;

/// <summary>
/// Pricing endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbritePricingApi
{
    /// <summary>Calculates the price for a ticketed item based on the supplied pricing request.</summary>
    /// <param name="request">An object containing the pricing calculation parameters.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The raw JSON response string as returned by the Eventbrite API, or <see langword="null"/>.</returns>
    Task<string?> CalculatePricingAsync(object request, CancellationToken cancellationToken = default);

    /// <summary>Returns the platform fee rates, optionally filtered by country and currency.</summary>
    /// <param name="country">Optional ISO 3166-1 alpha-2 country code to filter rates by.</param>
    /// <param name="currency">Optional ISO 4217 currency code to filter rates by.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The raw JSON response string as returned by the Eventbrite API, or <see langword="null"/>.</returns>
    Task<string?> ListPricingAsync(string? country = null, string? currency = null, CancellationToken cancellationToken = default);
}
