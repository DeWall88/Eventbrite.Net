using Eventbrite.Models;
using Microsoft.AspNetCore.WebUtilities;
using System.Text.Json;

namespace Eventbrite.Services;

/// <summary>
/// Abstract base that implements all Eventbrite domain methods once.
/// Concrete subclasses override only the three HTTP primitives below,
/// injecting their own authentication strategy.
/// </summary>
public abstract class EventbriteApiServiceBase : IEventbriteApiService
{
    #region HTTP primitives

    /// <summary>
    /// Executes an authenticated GET request against the Eventbrite API and deserializes the JSON response.
    /// </summary>
    /// <typeparam name="T">The type to deserialize the response into.</typeparam>
    /// <param name="path">The relative path to the Eventbrite API endpoint.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The deserialized <typeparamref name="T"/>.</returns>
    protected abstract Task<T> GetAsync<T>(string path, CancellationToken cancellationToken);

    /// <summary>
    /// Executes an authenticated POST request with a JSON body against the Eventbrite API and deserializes the JSON response.
    /// </summary>
    /// <typeparam name="TRequest">The type of the request body.</typeparam>
    /// <typeparam name="TResponse">The type to deserialize the response into.</typeparam>
    /// <param name="path">The relative path to the Eventbrite API endpoint.</param>
    /// <param name="body">The request body to serialize and send.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The deserialized <typeparamref name="TResponse"/>.</returns>
    protected abstract Task<TResponse> PostAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken cancellationToken);

    /// <summary>
    /// Executes an authenticated DELETE request against the Eventbrite API.
    /// </summary>
    /// <param name="path">The relative path to the Eventbrite API endpoint.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    protected abstract Task DeleteAsync(string path, CancellationToken cancellationToken);

    /// <summary>
    /// Appends non-null query parameters to <paramref name="basePath"/> using <see cref="QueryHelpers"/>.
    /// Entries with a <see langword="null"/> value are silently omitted.
    /// </summary>
    /// <param name="basePath">The base relative path to append query parameters to.</param>
    /// <param name="query">A dictionary of query parameter names and their optional values.</param>
    /// <returns>The <paramref name="basePath"/> with any non-null query parameters appended.</returns>
    protected static string BuildPath(string basePath, IDictionary<string, string?> query)
    {
        var nonNull = query
            .Where(kv => kv.Value is not null)
            .ToDictionary(kv => kv.Key, kv => kv.Value);

        return nonNull.Count > 0 ? QueryHelpers.AddQueryString(basePath, nonNull) : basePath;
    }

    #endregion

    #region User & Organization

    /// <inheritdoc/>
    public Task<User?> GetMyProfileAsync(CancellationToken cancellationToken = default)
        => GetAsync<User?>("users/me/", cancellationToken);

    /// <inheritdoc/>
    public Task<User?> GetUserByIdAsync(string userId, CancellationToken cancellationToken = default)
        => GetAsync<User?>($"users/{userId}/", cancellationToken);

    /// <inheritdoc/>
    public Task<OrganizationListResponse?> GetMyOrganizationsAsync(CancellationToken cancellationToken = default)
        => GetAsync<OrganizationListResponse?>("users/me/organizations/", cancellationToken);

    /// <inheritdoc/>
    public Task<OrganizationListResponse?> GetOrganizationsByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        => GetAsync<OrganizationListResponse?>($"users/{userId}/organizations/", cancellationToken);

    #endregion

    #region Events

    /// <inheritdoc/>
    public Task<Event?> GetEventByIdAsync(string eventId, string[]? expansions = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"events/{eventId}/", new Dictionary<string, string?>
        {
            ["expand"] = expansions is { Length: > 0 } ? string.Join(",", expansions) : null
        });
        return GetAsync<Event?>(path, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Event?> CreateEventAsync(string organizationId, CreateEventRequest request, CancellationToken cancellationToken = default)
        => PostAsync<CreateEventRequest, Event?>($"organizations/{organizationId}/events/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<Event?> UpdateEventAsync(string eventId, UpdateEventRequest request, CancellationToken cancellationToken = default)
        => PostAsync<UpdateEventRequest, Event?>($"events/{eventId}/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<Event?> CreateEventAsync(string organizationId, Event request, CancellationToken cancellationToken = default)
        => PostAsync<Event, Event?>($"organizations/{organizationId}/events/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<Event?> UpdateEventAsync(string eventId, Event request, CancellationToken cancellationToken = default)
        => PostAsync<Event, Event?>($"events/{eventId}/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<EventListResponse?> ListEventsByOrganizationAsync(string organizationId, string? continuation = null, int? pageSize = null, string[]? expansions = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"organizations/{organizationId}/events/", new Dictionary<string, string?>
        {
            ["continuation"] = continuation,
            ["page_size"] = pageSize?.ToString(),
            ["expand"] = expansions is { Length: > 0 } ? string.Join(",", expansions) : null
        });
        return GetAsync<EventListResponse?>(path, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<EventListResponse?> ListEventsByVenueAsync(string venueId, string? continuation = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"venues/{venueId}/events/", new Dictionary<string, string?>
        {
            ["continuation"] = continuation
        });
        return GetAsync<EventListResponse?>(path, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<EventListResponse?> ListEventsBySeriesAsync(string seriesId, string? continuation = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"series/{seriesId}/events/", new Dictionary<string, string?>
        {
            ["continuation"] = continuation
        });
        return GetAsync<EventListResponse?>(path, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task PublishEventAsync(string eventId, CancellationToken cancellationToken = default)
        => await PostAsync<object, object?>($"events/{eventId}/publish/", new { }, cancellationToken);

    /// <inheritdoc/>
    public async Task UnpublishEventAsync(string eventId, CancellationToken cancellationToken = default)
        => await PostAsync<object, object?>($"events/{eventId}/unpublish/", new { }, cancellationToken);

    /// <inheritdoc/>
    public Task<Event?> CopyEventAsync(string eventId, CancellationToken cancellationToken = default)
        => PostAsync<object, Event?>($"events/{eventId}/copy/", new { }, cancellationToken);

    /// <inheritdoc/>
    public async Task CancelEventAsync(string eventId, CancellationToken cancellationToken = default)
        => await PostAsync<object, object?>($"events/{eventId}/cancel/", new { }, cancellationToken);

    /// <inheritdoc/>
    public Task DeleteEventAsync(string eventId, CancellationToken cancellationToken = default)
        => DeleteAsync($"events/{eventId}/", cancellationToken);

    #endregion

    #region Attendees

    /// <inheritdoc/>
    public Task<Attendee?> GetAttendeeByIdAsync(string eventId, string attendeeId, string[]? expansions = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"events/{eventId}/attendees/{attendeeId}/", new Dictionary<string, string?>
        {
            ["expand"] = expansions is { Length: > 0 } ? string.Join(",", expansions) : null
        });
        return GetAsync<Attendee?>(path, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<AttendeeListResponse?> ListAttendeesByEventAsync(string eventId, string? continuation = null, int? pageSize = null, string[]? expansions = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"events/{eventId}/attendees/", new Dictionary<string, string?>
        {
            ["continuation"] = continuation,
            ["page_size"] = pageSize?.ToString(),
            ["expand"] = expansions is { Length: > 0 } ? string.Join(",", expansions) : null
        });
        return GetAsync<AttendeeListResponse?>(path, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<AttendeeListResponse?> ListAttendeesByOrganizationAsync(string organizationId, string? continuation = null, int? pageSize = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"organizations/{organizationId}/attendees/", new Dictionary<string, string?>
        {
            ["continuation"] = continuation,
            ["page_size"] = pageSize?.ToString()
        });
        return GetAsync<AttendeeListResponse?>(path, cancellationToken);
    }

    #endregion

    #region Orders

    /// <inheritdoc/>
    public Task<Order?> GetOrderByIdAsync(string orderId, string[]? expansions = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"orders/{orderId}/", new Dictionary<string, string?>
        {
            ["expand"] = expansions is { Length: > 0 } ? string.Join(",", expansions) : null
        });
        return GetAsync<Order?>(path, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OrderListResponse?> ListOrdersByOrganizationAsync(string organizationId, string? continuation = null, int? pageSize = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"organizations/{organizationId}/orders/", new Dictionary<string, string?>
        {
            ["continuation"] = continuation,
            ["page_size"] = pageSize?.ToString()
        });
        return GetAsync<OrderListResponse?>(path, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OrderListResponse?> ListOrdersByEventAsync(string eventId, string? continuation = null, int? pageSize = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"events/{eventId}/orders/", new Dictionary<string, string?>
        {
            ["continuation"] = continuation,
            ["page_size"] = pageSize?.ToString()
        });
        return GetAsync<OrderListResponse?>(path, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OrderListResponse?> ListOrdersByUserAsync(string userId, string? continuation = null, int? pageSize = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"users/{userId}/orders/", new Dictionary<string, string?>
        {
            ["continuation"] = continuation,
            ["page_size"] = pageSize?.ToString()
        });
        return GetAsync<OrderListResponse?>(path, cancellationToken);
    }

    #endregion

    #region Ticket Classes

    /// <inheritdoc/>
    public Task<TicketClass?> GetTicketClassAsync(string eventId, string ticketClassId, CancellationToken cancellationToken = default)
        => GetAsync<TicketClass?>($"events/{eventId}/ticket_classes/{ticketClassId}/", cancellationToken);

    /// <inheritdoc/>
    public Task<TicketClass?> CreateTicketClassAsync(string eventId, CreateTicketClassRequest request, CancellationToken cancellationToken = default)
        => PostAsync<CreateTicketClassRequest, TicketClass?>($"events/{eventId}/ticket_classes/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<TicketClass?> UpdateTicketClassAsync(string eventId, string ticketClassId, UpdateTicketClassRequest request, CancellationToken cancellationToken = default)
        => PostAsync<UpdateTicketClassRequest, TicketClass?>($"events/{eventId}/ticket_classes/{ticketClassId}/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<TicketClass?> CreateTicketClassAsync(string eventId, TicketClass request, CancellationToken cancellationToken = default)
        => PostAsync<TicketClass, TicketClass?>($"events/{eventId}/ticket_classes/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<TicketClass?> UpdateTicketClassAsync(string eventId, string ticketClassId, TicketClass request, CancellationToken cancellationToken = default)
        => PostAsync<TicketClass, TicketClass?>($"events/{eventId}/ticket_classes/{ticketClassId}/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<TicketClassListResponse?> ListTicketClassesByEventAsync(string eventId, string? continuation = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"events/{eventId}/ticket_classes/", new Dictionary<string, string?>
        {
            ["continuation"] = continuation
        });
        return GetAsync<TicketClassListResponse?>(path, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TicketClassListResponse?> ListTicketClassesForSaleAsync(string eventId, string? continuation = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"events/{eventId}/ticket_classes/for_sale/", new Dictionary<string, string?>
        {
            ["continuation"] = continuation
        });
        return GetAsync<TicketClassListResponse?>(path, cancellationToken);
    }

    #endregion

    #region Ticket Groups

    /// <inheritdoc/>
    public Task<TicketGroup?> GetTicketGroupAsync(string ticketGroupId, CancellationToken cancellationToken = default)
        => GetAsync<TicketGroup?>($"ticket_groups/{ticketGroupId}/", cancellationToken);

    /// <inheritdoc/>
    public Task<TicketGroup?> CreateTicketGroupAsync(string organizationId, TicketGroup request, CancellationToken cancellationToken = default)
        => PostAsync<TicketGroup, TicketGroup?>($"organizations/{organizationId}/ticket_groups/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<TicketGroup?> UpdateTicketGroupAsync(string ticketGroupId, TicketGroup request, CancellationToken cancellationToken = default)
        => PostAsync<TicketGroup, TicketGroup?>($"ticket_groups/{ticketGroupId}/", request, cancellationToken);

    /// <inheritdoc/>
    public async Task AddTicketClassToGroupAsync(string organizationId, string eventId, string ticketClassId, CancellationToken cancellationToken = default)
        => await PostAsync<object, object?>($"organizations/{organizationId}/events/{eventId}/ticket_classes/{ticketClassId}/ticket_groups/", new { }, cancellationToken);

    /// <inheritdoc/>
    public Task<TicketGroup[]?> ListTicketGroupsByOrganizationAsync(string organizationId, CancellationToken cancellationToken = default)
        => GetAsync<TicketGroup[]?>($"organizations/{organizationId}/ticket_groups/", cancellationToken);

    /// <inheritdoc/>
    public Task DeleteTicketGroupAsync(string ticketGroupId, CancellationToken cancellationToken = default)
        => DeleteAsync($"ticket_groups/{ticketGroupId}/", cancellationToken);

    #endregion

    #region Venues

    /// <inheritdoc/>
    public Task<Venue?> GetVenueAsync(string venueId, CancellationToken cancellationToken = default)
        => GetAsync<Venue?>($"venues/{venueId}/", cancellationToken);

    /// <inheritdoc/>
    public Task<Venue?> CreateVenueAsync(string organizationId, Venue request, CancellationToken cancellationToken = default)
        => PostAsync<Venue, Venue?>($"organizations/{organizationId}/venues/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<Venue?> UpdateVenueAsync(string venueId, Venue request, CancellationToken cancellationToken = default)
        => PostAsync<Venue, Venue?>($"venues/{venueId}/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<VenueListResponse?> ListVenuesByOrganizationAsync(string organizationId, string? continuation = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"organizations/{organizationId}/venues/", new Dictionary<string, string?>
        {
            ["continuation"] = continuation
        });
        return GetAsync<VenueListResponse?>(path, cancellationToken);
    }

    #endregion

    #region Discounts

    /// <inheritdoc/>
    public Task<Discount?> GetDiscountAsync(string discountId, CancellationToken cancellationToken = default)
        => GetAsync<Discount?>($"discounts/{discountId}/", cancellationToken);

    /// <inheritdoc/>
    public Task<Discount?> CreateDiscountAsync(string organizationId, Discount request, CancellationToken cancellationToken = default)
        => PostAsync<Discount, Discount?>($"organizations/{organizationId}/discounts/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<Discount?> UpdateDiscountAsync(string discountId, Discount request, CancellationToken cancellationToken = default)
        => PostAsync<Discount, Discount?>($"discounts/{discountId}/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<DiscountListResponse?> SearchDiscountsAsync(string organizationId, string? scope = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"organizations/{organizationId}/discounts/", new Dictionary<string, string?>
        {
            ["scope"] = scope
        });
        return GetAsync<DiscountListResponse?>(path, cancellationToken);
    }

    /// <inheritdoc/>
    public Task DeleteDiscountAsync(string discountId, CancellationToken cancellationToken = default)
        => DeleteAsync($"discounts/{discountId}/", cancellationToken);

    #endregion

    #region Categories & Formats

    /// <inheritdoc/>
    public Task<Category?> GetCategoryAsync(string categoryId, CancellationToken cancellationToken = default)
        => GetAsync<Category?>($"categories/{categoryId}/", cancellationToken);

    /// <inheritdoc/>
    public Task<Subcategory?> GetSubcategoryAsync(string subcategoryId, CancellationToken cancellationToken = default)
        => GetAsync<Subcategory?>($"subcategories/{subcategoryId}/", cancellationToken);

    /// <inheritdoc/>
    public Task<CategoryListResponse?> ListCategoriesAsync(CancellationToken cancellationToken = default)
        => GetAsync<CategoryListResponse?>("categories/", cancellationToken);

    /// <inheritdoc/>
    public Task<CategoryListResponse?> ListSubcategoriesAsync(CancellationToken cancellationToken = default)
        => GetAsync<CategoryListResponse?>("subcategories/", cancellationToken);

    /// <inheritdoc/>
    public Task<Format?> GetFormatAsync(string formatId, CancellationToken cancellationToken = default)
        => GetAsync<Format?>($"formats/{formatId}/", cancellationToken);

    /// <inheritdoc/>
    public Task<FormatListResponse?> ListFormatsAsync(CancellationToken cancellationToken = default)
        => GetAsync<FormatListResponse?>("formats/", cancellationToken);

    #endregion

    #region Questions (Canned & Custom)

    /// <inheritdoc/>
    public Task<QuestionListResponse?> ListCannedQuestionsAsync(string eventId, CancellationToken cancellationToken = default)
        => GetAsync<QuestionListResponse?>($"events/{eventId}/canned_questions/", cancellationToken);

    /// <inheritdoc/>
    public Task<CannedQuestion?> GetCannedQuestionAsync(string eventId, string questionId, CancellationToken cancellationToken = default)
        => GetAsync<CannedQuestion?>($"event/{eventId}/canned_questions/{questionId}", cancellationToken);

    /// <inheritdoc/>
    public Task<CannedQuestion?> CreateCannedQuestionAsync(string eventId, CannedQuestion request, CancellationToken cancellationToken = default)
        => PostAsync<CannedQuestion, CannedQuestion?>($"events/{eventId}/canned_questions/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<CannedQuestion?> UpdateCannedQuestionAsync(string eventId, string questionId, CannedQuestion request, CancellationToken cancellationToken = default)
        => PostAsync<CannedQuestion, CannedQuestion?>($"event/{eventId}/canned_questions/{questionId}", request, cancellationToken);

    /// <inheritdoc/>
    public Task DeleteCannedQuestionAsync(string eventId, string questionId, CancellationToken cancellationToken = default)
        => DeleteAsync($"event/{eventId}/canned_questions/{questionId}", cancellationToken);

    /// <inheritdoc/>
    public Task<QuestionListResponse?> ListCustomQuestionsAsync(string eventId, CancellationToken cancellationToken = default)
        => GetAsync<QuestionListResponse?>($"events/{eventId}/questions/", cancellationToken);

    /// <inheritdoc/>
    public Task<Question?> CreateCustomQuestionAsync(string eventId, Question request, CancellationToken cancellationToken = default)
        => PostAsync<Question, Question?>($"events/{eventId}/questions/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<Question?> GetCustomQuestionAsync(string eventId, string questionId, CancellationToken cancellationToken = default)
        => GetAsync<Question?>($"events/{eventId}/questions/{questionId}/", cancellationToken);

    /// <inheritdoc/>
    public Task DeleteCustomQuestionAsync(string eventId, string questionId, CancellationToken cancellationToken = default)
        => DeleteAsync($"events/{eventId}/questions/{questionId}/", cancellationToken);

    #endregion

    #region Webhooks

    /// <inheritdoc/>
    public Task<Webhook?> CreateWebhookAsync(string organizationId, Webhook request, CancellationToken cancellationToken = default)
        => PostAsync<Webhook, Webhook?>($"organizations/{organizationId}/webhooks/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<WebhookListResponse?> ListWebhooksByOrganizationAsync(string organizationId, CancellationToken cancellationToken = default)
        => GetAsync<WebhookListResponse?>($"organizations/{organizationId}/webhooks/", cancellationToken);

    /// <inheritdoc/>
    public Task DeleteWebhookAsync(string webhookId, CancellationToken cancellationToken = default)
        => DeleteAsync($"webhooks/{webhookId}/", cancellationToken);

    #endregion

    #region Display Settings & Ticket Buyer Settings

    /// <inheritdoc/>
    public Task<DisplaySettings?> GetDisplaySettingsAsync(string eventId, CancellationToken cancellationToken = default)
        => GetAsync<DisplaySettings?>($"events/{eventId}/display_settings/", cancellationToken);

    /// <inheritdoc/>
    public Task<DisplaySettings?> UpdateDisplaySettingsAsync(string eventId, DisplaySettings request, CancellationToken cancellationToken = default)
        => PostAsync<DisplaySettings, DisplaySettings?>($"events/{eventId}/display_settings/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<TicketBuyerSettings?> GetTicketBuyerSettingsAsync(string eventId, CancellationToken cancellationToken = default)
        => GetAsync<TicketBuyerSettings?>($"events/{eventId}/ticket_buyer_settings/", cancellationToken);

    /// <inheritdoc/>
    public Task<TicketBuyerSettings?> UpdateTicketBuyerSettingsAsync(string eventId, TicketBuyerSettings request, CancellationToken cancellationToken = default)
        => PostAsync<TicketBuyerSettings, TicketBuyerSettings?>($"events/{eventId}/ticket_buyer_settings/", request, cancellationToken);

    #endregion

    #region Inventory Tiers & Capacity

    /// <inheritdoc/>
    public Task<InventoryTier?> GetInventoryTierAsync(string eventId, string tierId, CancellationToken cancellationToken = default)
        => GetAsync<InventoryTier?>($"events/{eventId}/inventory_tiers/{tierId}/", cancellationToken);

    /// <inheritdoc/>
    public Task<InventoryTier?> CreateInventoryTierAsync(string eventId, InventoryTier request, CancellationToken cancellationToken = default)
        => PostAsync<InventoryTier, InventoryTier?>($"events/{eventId}/inventory_tiers/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<InventoryTier?> UpdateInventoryTierAsync(string eventId, string tierId, InventoryTier request, CancellationToken cancellationToken = default)
        => PostAsync<InventoryTier, InventoryTier?>($"events/{eventId}/inventory_tiers/{tierId}/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<InventoryTierListResponse?> ListInventoryTiersByEventAsync(string eventId, CancellationToken cancellationToken = default)
        => GetAsync<InventoryTierListResponse?>($"events/{eventId}/inventory_tiers/", cancellationToken);

    /// <inheritdoc/>
    public Task DeleteInventoryTierAsync(string eventId, string tierId, CancellationToken cancellationToken = default)
        => DeleteAsync($"events/{eventId}/inventory_tiers/{tierId}/", cancellationToken);

    /// <inheritdoc/>
    public Task<CapacityTier?> GetCapacityTierAsync(string eventId, CancellationToken cancellationToken = default)
        => GetAsync<CapacityTier?>($"events/{eventId}/capacity_tier/", cancellationToken);

    /// <inheritdoc/>
    public Task<CapacityTier?> UpdateCapacityTierAsync(string eventId, UpdateCapacityTierRequest request, CancellationToken cancellationToken = default)
        => PostAsync<UpdateCapacityTierRequest, CapacityTier?>($"events/{eventId}/capacity_tier/", request, cancellationToken);

    /// <inheritdoc/>
    public Task<CapacityTier?> UpdateCapacityTierAsync(string eventId, CapacityTier request, CancellationToken cancellationToken = default)
        => PostAsync<CapacityTier, CapacityTier?>($"events/{eventId}/capacity_tier/", request, cancellationToken);

    #endregion

    #region Structured Content

    /// <inheritdoc/>
    public Task<StructuredContentPage?> GetStructuredContentAsync(string eventId, CancellationToken cancellationToken = default)
        => GetAsync<StructuredContentPage?>($"events/{eventId}/structured_content/", cancellationToken);

    /// <inheritdoc/>
    public Task<StructuredContentPage?> GetStructuredContentEditAsync(string eventId, CancellationToken cancellationToken = default)
        => GetAsync<StructuredContentPage?>($"events/{eventId}/structured_content/edit/", cancellationToken);

    /// <inheritdoc/>
    public Task<StructuredContentPage?> SetStructuredContentAsync(string eventId, int version, StructuredContentPage request, CancellationToken cancellationToken = default)
        => PostAsync<StructuredContentPage, StructuredContentPage?>($"events/{eventId}/structured_content/{version}/", request, cancellationToken);

    #endregion

    #region Event Teams

    /// <inheritdoc/>
    public Task<TeamListResponse?> ListTeamsByEventAsync(string eventId, CancellationToken cancellationToken = default)
        => GetAsync<TeamListResponse?>($"events/{eventId}/teams/", cancellationToken);

    /// <inheritdoc/>
    public Task<EventTeam?> GetTeamByIdAsync(string eventId, string teamId, CancellationToken cancellationToken = default)
        => GetAsync<EventTeam?>($"events/{eventId}/teams/{teamId}/", cancellationToken);

    /// <inheritdoc/>
    public Task<AttendeeListResponse?> ListAttendeesByTeamAsync(string eventId, string teamId, CancellationToken cancellationToken = default)
        => GetAsync<AttendeeListResponse?>($"events/{eventId}/teams/{teamId}/attendees/", cancellationToken);

    /// <inheritdoc/>
    public Task<EventTeam?> CreateTeamAsync(string eventId, EventTeam request, CancellationToken cancellationToken = default)
        => PostAsync<EventTeam, EventTeam?>($"events/{eventId}/teams/create/", request, cancellationToken);

    /// <inheritdoc/>
    public async Task<bool> VerifyTeamPasswordAsync(string eventId, string teamId, string password, CancellationToken cancellationToken = default)
    {
        try
        {
            await PostAsync<object, object?>($"events/{eventId}/teams/{teamId}/check_password/", new { password }, cancellationToken);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <inheritdoc/>
    public Task<TeamListResponse?> SearchTeamsAsync(string eventId, string term, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"events/{eventId}/teams/search/", new Dictionary<string, string?>
        {
            ["term"] = term
        });
        return GetAsync<TeamListResponse?>(path, cancellationToken);
    }

    #endregion

    #region Organization Members & Roles

    /// <inheritdoc/>
    public Task<OrganizationMember[]?> ListOrganizationMembersAsync(string organizationId, CancellationToken cancellationToken = default)
        => GetAsync<OrganizationMember[]?>($"organizations/{organizationId}/members/", cancellationToken);

    /// <inheritdoc/>
    public Task<Role[]?> ListOrganizationRolesAsync(string organizationId, CancellationToken cancellationToken = default)
        => GetAsync<Role[]?>($"organizations/{organizationId}/roles/", cancellationToken);

    #endregion

    #region Media

    /// <inheritdoc/>
    public Task<Image?> GetMediaAsync(string mediaId, int? width = null, int? height = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"media/{mediaId}/", new Dictionary<string, string?>
        {
            ["width"] = width?.ToString(),
            ["height"] = height?.ToString()
        });
        return GetAsync<Image?>(path, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Image?> InitiateMediaUploadAsync(string mediaType, CancellationToken cancellationToken = default)
        => PostAsync<object, Image?>("media/upload/", new { type = mediaType }, cancellationToken);

    /// <inheritdoc/>
    public Task<Image?> GetMediaUploadStatusAsync(string uploadToken, CancellationToken cancellationToken = default)
    {
        var path = BuildPath("media/upload/", new Dictionary<string, string?>
        {
            ["token"] = uploadToken
        });
        return GetAsync<Image?>(path, cancellationToken);
    }

    #endregion

    #region Reports

    /// <inheritdoc/>
    public async Task<string?> GetSalesReportAsync(string organizationId, string? eventId = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath("reports/sales/", new Dictionary<string, string?>
        {
            ["organization_id"] = organizationId,
            ["event_ids"] = eventId
        });
        var element = await GetAsync<JsonElement>(path, cancellationToken);
        return element.GetRawText();
    }

    /// <inheritdoc/>
    public async Task<string?> GetAttendeeReportAsync(string organizationId, string? eventId = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath("reports/attendees/", new Dictionary<string, string?>
        {
            ["organization_id"] = organizationId,
            ["event_ids"] = eventId
        });
        var element = await GetAsync<JsonElement>(path, cancellationToken);
        return element.GetRawText();
    }

    #endregion

    #region Pricing

    /// <inheritdoc/>
    public async Task<string?> CalculatePricingAsync(object request, CancellationToken cancellationToken = default)
    {
        var element = await PostAsync<object, JsonElement>("pricing/calculate_price_for_item/", request, cancellationToken);
        return element.GetRawText();
    }

    /// <inheritdoc/>
    public async Task<string?> ListPricingAsync(string? country = null, string? currency = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath("pricing/fee_rates/", new Dictionary<string, string?>
        {
            ["country"] = country,
            ["currency"] = currency
        });
        var element = await GetAsync<JsonElement>(path, cancellationToken);
        return element.GetRawText();
    }

    #endregion

    #region Miscellaneous

    /// <inheritdoc/>
    public Task<MultipartText?> GetEventDescriptionAsync(string eventId, CancellationToken cancellationToken = default)
        => GetAsync<MultipartText?>($"events/{eventId}/description/", cancellationToken);

    /// <inheritdoc/>
    public Task<EventSeriesDate?> GetEventSeriesAsync(string seriesId, CancellationToken cancellationToken = default)
        => GetAsync<EventSeriesDate?>($"series/{seriesId}/", cancellationToken);

    /// <inheritdoc/>
    public async Task CreateEventScheduleAsync(string eventId, object request, CancellationToken cancellationToken = default)
        => await PostAsync<object, object?>($"events/{eventId}/schedules/", request, cancellationToken);

    /// <inheritdoc/>
    public async Task<string?> GetBalanceAsync(string organizationId, string eventId, CancellationToken cancellationToken = default)
    {
        var element = await GetAsync<JsonElement>($"balance/{organizationId}/events/{eventId}/", cancellationToken);
        return element.GetRawText();
    }

    /// <inheritdoc/>
    public Task<SeatMap[]?> ListSeatMapsByOrganizationAsync(string organizationId, string? venueId = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"organizations/{organizationId}/seatmaps/", new Dictionary<string, string?>
        {
            ["venue_id"] = venueId
        });
        return GetAsync<SeatMap[]?>(path, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SeatMap?> CreateSeatMapForEventAsync(string eventId, SeatMap request, CancellationToken cancellationToken = default)
        => PostAsync<SeatMap, SeatMap?>($"events/{eventId}/seatmaps/", request, cancellationToken);

    /// <inheritdoc/>
    public async Task<string?> GetTextOverridesAsync(string organizationId, string? locale = null, string? eventId = null, CancellationToken cancellationToken = default)
    {
        var path = BuildPath($"organizations/{organizationId}/text_overrides/", new Dictionary<string, string?>
        {
            ["locale"] = locale,
            ["event_id"] = eventId
        });
        var element = await GetAsync<JsonElement>(path, cancellationToken);
        return element.GetRawText();
    }

    /// <inheritdoc/>
    public async Task<string?> CreateTextOverridesAsync(string organizationId, object request, CancellationToken cancellationToken = default)
    {
        var element = await PostAsync<object, JsonElement>($"organizations/{organizationId}/text_overrides/", request, cancellationToken);
        return element.GetRawText();
    }

    #endregion
}
