using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Order-focused endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteOrdersApi
{
    /// <summary>Returns a single order by its unique identifier.</summary>
    /// <param name="orderId">The unique identifier of the order.</param>
    /// <param name="expansions">Optional expansion keys to embed related sub-objects inline in the response.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Order"/>, or <see langword="null"/> if not found.</returns>
    Task<Order?> GetOrderByIdAsync(string orderId, string[]? expansions = null, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of orders placed under an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="pageSize">Maximum number of results per page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="OrderListResponse"/> containing the page of orders, or <see langword="null"/>.</returns>
    Task<OrderListResponse?> ListOrdersByOrganizationAsync(string organizationId, string? continuation = null, int? pageSize = null, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of orders for a specific event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="pageSize">Maximum number of results per page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="OrderListResponse"/> containing the page of orders, or <see langword="null"/>.</returns>
    Task<OrderListResponse?> ListOrdersByEventAsync(string eventId, string? continuation = null, int? pageSize = null, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of orders placed by a specific user.</summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="pageSize">Maximum number of results per page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="OrderListResponse"/> containing the page of orders, or <see langword="null"/>.</returns>
    Task<OrderListResponse?> ListOrdersByUserAsync(string userId, string? continuation = null, int? pageSize = null, CancellationToken cancellationToken = default);
}
