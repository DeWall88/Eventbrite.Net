using System.Runtime.CompilerServices;
using Eventbrite.Models;
using Eventbrite.Services;

namespace Eventbrite.Helpers;

/// <summary>
/// High-level pagination helpers for iterating Eventbrite list endpoints as <see cref="IAsyncEnumerable{T}"/>.
/// </summary>
public static class EventbritePaginationExtensions
{
    /// <summary>
    /// Iterates all events for an organization by following continuation tokens automatically.
    /// </summary>
    public static async IAsyncEnumerable<Event> ListAllEventsByOrganizationAsync(
        this IEventbriteApiService eventbrite,
        string organizationId,
        int? pageSize = null,
        string[]? expansions = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventbrite);

        string? continuation = null;

        while (true)
        {
            var page = await eventbrite.ListEventsByOrganizationAsync(organizationId, continuation, pageSize, expansions, cancellationToken);

            foreach (var item in page?.Events ?? [])
            {
                yield return item;
            }

            if (!TryGetNextContinuation(page?.Pagination, out continuation))
            {
                yield break;
            }
        }
    }

    /// <summary>
    /// Iterates all attendees for an event by following continuation tokens automatically.
    /// </summary>
    public static async IAsyncEnumerable<Attendee> ListAllAttendeesByEventAsync(
        this IEventbriteApiService eventbrite,
        string eventId,
        int? pageSize = null,
        string[]? expansions = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventbrite);

        string? continuation = null;

        while (true)
        {
            var page = await eventbrite.ListAttendeesByEventAsync(eventId, continuation, pageSize, expansions, cancellationToken);

            foreach (var item in page?.Attendees ?? [])
            {
                yield return item;
            }

            if (!TryGetNextContinuation(page?.Pagination, out continuation))
            {
                yield break;
            }
        }
    }

    /// <summary>
    /// Iterates all orders for an organization by following continuation tokens automatically.
    /// </summary>
    public static async IAsyncEnumerable<Order> ListAllOrdersByOrganizationAsync(
        this IEventbriteApiService eventbrite,
        string organizationId,
        int? pageSize = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventbrite);

        string? continuation = null;

        while (true)
        {
            var page = await eventbrite.ListOrdersByOrganizationAsync(organizationId, continuation, pageSize, cancellationToken);

            foreach (var item in page?.Orders ?? [])
            {
                yield return item;
            }

            if (!TryGetNextContinuation(page?.Pagination, out continuation))
            {
                yield break;
            }
        }
    }

    /// <summary>
    /// Iterates all orders for an event by following continuation tokens automatically.
    /// </summary>
    public static async IAsyncEnumerable<Order> ListAllOrdersByEventAsync(
        this IEventbriteApiService eventbrite,
        string eventId,
        int? pageSize = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventbrite);

        string? continuation = null;

        while (true)
        {
            var page = await eventbrite.ListOrdersByEventAsync(eventId, continuation, pageSize, cancellationToken);

            foreach (var item in page?.Orders ?? [])
            {
                yield return item;
            }

            if (!TryGetNextContinuation(page?.Pagination, out continuation))
            {
                yield break;
            }
        }
    }

    /// <summary>
    /// Iterates all orders for a user by following continuation tokens automatically.
    /// </summary>
    public static async IAsyncEnumerable<Order> ListAllOrdersByUserAsync(
        this IEventbriteApiService eventbrite,
        string userId,
        int? pageSize = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventbrite);

        string? continuation = null;

        while (true)
        {
            var page = await eventbrite.ListOrdersByUserAsync(userId, continuation, pageSize, cancellationToken);

            foreach (var item in page?.Orders ?? [])
            {
                yield return item;
            }

            if (!TryGetNextContinuation(page?.Pagination, out continuation))
            {
                yield break;
            }
        }
    }

    /// <summary>
    /// Iterates all ticket classes for an event by following continuation tokens automatically.
    /// </summary>
    public static async IAsyncEnumerable<TicketClass> ListAllTicketClassesByEventAsync(
        this IEventbriteApiService eventbrite,
        string eventId,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventbrite);

        string? continuation = null;

        while (true)
        {
            var page = await eventbrite.ListTicketClassesByEventAsync(eventId, continuation, cancellationToken);

            foreach (var item in page?.TicketClasses ?? [])
            {
                yield return item;
            }

            if (!TryGetNextContinuation(page?.Pagination, out continuation))
            {
                yield break;
            }
        }
    }

    private static bool TryGetNextContinuation(Pagination? pagination, out string? continuation)
    {
        continuation = pagination?.Continuation;

        if (string.IsNullOrWhiteSpace(continuation))
        {
            return false;
        }

        if (pagination?.HasMoreItems is false)
        {
            return false;
        }

        return true;
    }
}
