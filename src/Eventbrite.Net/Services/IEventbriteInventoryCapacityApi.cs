using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Inventory-tier and capacity endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteInventoryCapacityApi
{
    /// <summary>Returns a single inventory tier for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="tierId">The unique identifier of the inventory tier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="InventoryTier"/>, or <see langword="null"/> if not found.</returns>
    Task<InventoryTier?> GetInventoryTierAsync(string eventId, string tierId, CancellationToken cancellationToken = default);

    /// <summary>Creates a new inventory tier for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body describing the inventory tier to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="InventoryTier"/>, or <see langword="null"/>.</returns>
    Task<InventoryTier?> CreateInventoryTierAsync(string eventId, InventoryTier request, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing inventory tier for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="tierId">The unique identifier of the inventory tier.</param>
    /// <param name="request">The request body containing updated inventory tier fields.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="InventoryTier"/>, or <see langword="null"/>.</returns>
    Task<InventoryTier?> UpdateInventoryTierAsync(string eventId, string tierId, InventoryTier request, CancellationToken cancellationToken = default);

    /// <summary>Returns all inventory tiers for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="InventoryTierListResponse"/> containing the inventory tiers, or <see langword="null"/>.</returns>
    Task<InventoryTierListResponse?> ListInventoryTiersByEventAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Permanently deletes an inventory tier from an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="tierId">The unique identifier of the inventory tier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task DeleteInventoryTierAsync(string eventId, string tierId, CancellationToken cancellationToken = default);

    /// <summary>Returns the capacity tier configuration for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="CapacityTier"/>, or <see langword="null"/> if not found.</returns>
    Task<CapacityTier?> GetCapacityTierAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Updates the capacity tier configuration for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body containing updated capacity tier fields.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="CapacityTier"/>, or <see langword="null"/>.</returns>
    Task<CapacityTier?> UpdateCapacityTierAsync(string eventId, UpdateCapacityTierRequest request, CancellationToken cancellationToken = default);

    /// <summary>Updates the capacity tier configuration for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body containing updated capacity tier fields.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="CapacityTier"/>, or <see langword="null"/>.</returns>
    [Obsolete("Use the overload that accepts UpdateCapacityTierRequest.")]
    Task<CapacityTier?> UpdateCapacityTierAsync(string eventId, CapacityTier request, CancellationToken cancellationToken = default);
}
