using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Discount endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteDiscountsApi
{
    /// <summary>Returns a single discount by its unique identifier.</summary>
    /// <param name="discountId">The unique identifier of the discount.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Discount"/>, or <see langword="null"/> if not found.</returns>
    Task<Discount?> GetDiscountAsync(string discountId, CancellationToken cancellationToken = default);

    /// <summary>Creates a new discount under an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="request">The request body describing the discount to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="Discount"/>, or <see langword="null"/>.</returns>
    Task<Discount?> CreateDiscountAsync(string organizationId, Discount request, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing discount.</summary>
    /// <param name="discountId">The unique identifier of the discount.</param>
    /// <param name="request">The request body containing updated discount fields.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="Discount"/>, or <see langword="null"/>.</returns>
    Task<Discount?> UpdateDiscountAsync(string discountId, Discount request, CancellationToken cancellationToken = default);

    /// <summary>Searches for discounts within an organization, optionally filtered by scope.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="scope">Optional scope filter (e.g. <c>event</c> or <c>ticket</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="DiscountListResponse"/> containing matching discounts, or <see langword="null"/>.</returns>
    Task<DiscountListResponse?> SearchDiscountsAsync(string organizationId, string? scope = null, CancellationToken cancellationToken = default);

    /// <summary>Permanently deletes a discount.</summary>
    /// <param name="discountId">The unique identifier of the discount.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task DeleteDiscountAsync(string discountId, CancellationToken cancellationToken = default);
}
