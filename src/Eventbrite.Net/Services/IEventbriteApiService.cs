using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Shared domain interface for all Eventbrite API endpoint methods.
/// </summary>
public interface IEventbriteApiService
{
    // ── User & Organization ────────────────────────────────────────────────

    /// <summary>Returns the profile of the currently authenticated user.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The authenticated user's <see cref="User"/> profile, or <see langword="null"/> if not found.</returns>
    Task<User?> GetMyProfileAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the profile of a user by their unique identifier.</summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="User"/> profile, or <see langword="null"/> if not found.</returns>
    Task<User?> GetUserByIdAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>Returns all organizations the authenticated user belongs to.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="OrganizationListResponse"/> containing the user's organizations, or <see langword="null"/>.</returns>
    Task<OrganizationListResponse?> GetMyOrganizationsAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns all organizations a specific user belongs to.</summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="OrganizationListResponse"/> containing the user's organizations, or <see langword="null"/>.</returns>
    Task<OrganizationListResponse?> GetOrganizationsByUserIdAsync(string userId, CancellationToken cancellationToken = default);

    // ── Events ────────────────────────────────────────────────────────────

    /// <summary>Returns a single event by its unique identifier.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="expansions">Optional expansion keys to embed related sub-objects inline in the response.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Event"/>, or <see langword="null"/> if not found.</returns>
    Task<Event?> GetEventByIdAsync(string eventId, string[]? expansions = null, CancellationToken cancellationToken = default);

    /// <summary>Creates a new event under the specified organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="request">The request body describing the event to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="Event"/>, or <see langword="null"/>.</returns>
    Task<Event?> CreateEventAsync(string organizationId, Event request, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body containing updated event fields.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="Event"/>, or <see langword="null"/>.</returns>
    Task<Event?> UpdateEventAsync(string eventId, Event request, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of events belonging to an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="pageSize">Maximum number of results per page.</param>
    /// <param name="expansions">Optional expansion keys to embed related sub-objects inline in the response.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="EventListResponse"/> containing the page of events, or <see langword="null"/>.</returns>
    Task<EventListResponse?> ListEventsByOrganizationAsync(string organizationId, string? continuation = null, int? pageSize = null, string[]? expansions = null, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of events hosted at a specific venue.</summary>
    /// <param name="venueId">The unique identifier of the venue.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="EventListResponse"/> containing the page of events, or <see langword="null"/>.</returns>
    Task<EventListResponse?> ListEventsByVenueAsync(string venueId, string? continuation = null, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of events belonging to a recurring series.</summary>
    /// <param name="seriesId">The unique identifier of the event series.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="EventListResponse"/> containing the page of events, or <see langword="null"/>.</returns>
    Task<EventListResponse?> ListEventsBySeriesAsync(string seriesId, string? continuation = null, CancellationToken cancellationToken = default);

    /// <summary>Publishes a draft event, making it publicly visible.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task PublishEventAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Unpublishes a live event, reverting it to draft status.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task UnpublishEventAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Creates a copy of an existing event.</summary>
    /// <param name="eventId">The unique identifier of the event to copy.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The newly created copy as an <see cref="Event"/>, or <see langword="null"/>.</returns>
    Task<Event?> CopyEventAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Cancels a live event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task CancelEventAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Permanently deletes an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task DeleteEventAsync(string eventId, CancellationToken cancellationToken = default);

    // ── Attendees ─────────────────────────────────────────────────────────

    /// <summary>Returns a single attendee for an event by their unique identifier.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="attendeeId">The unique identifier of the attendee.</param>
    /// <param name="expansions">Optional expansion keys to embed related sub-objects inline in the response.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Attendee"/>, or <see langword="null"/> if not found.</returns>
    Task<Attendee?> GetAttendeeByIdAsync(string eventId, string attendeeId, string[]? expansions = null, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of attendees for a specific event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="pageSize">Maximum number of results per page.</param>
    /// <param name="expansions">Optional expansion keys to embed related sub-objects inline in the response.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="AttendeeListResponse"/> containing the page of attendees, or <see langword="null"/>.</returns>
    Task<AttendeeListResponse?> ListAttendeesByEventAsync(string eventId, string? continuation = null, int? pageSize = null, string[]? expansions = null, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of attendees across all events of an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="pageSize">Maximum number of results per page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="AttendeeListResponse"/> containing the page of attendees, or <see langword="null"/>.</returns>
    Task<AttendeeListResponse?> ListAttendeesByOrganizationAsync(string organizationId, string? continuation = null, int? pageSize = null, CancellationToken cancellationToken = default);

    // ── Orders ────────────────────────────────────────────────────────────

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

    // ── Ticket Classes ────────────────────────────────────────────────────

    /// <summary>Returns a single ticket class for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="ticketClassId">The unique identifier of the ticket class.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="TicketClass"/>, or <see langword="null"/> if not found.</returns>
    Task<TicketClass?> GetTicketClassAsync(string eventId, string ticketClassId, CancellationToken cancellationToken = default);

    /// <summary>Creates a new ticket class for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body describing the ticket class to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="TicketClass"/>, or <see langword="null"/>.</returns>
    Task<TicketClass?> CreateTicketClassAsync(string eventId, TicketClass request, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing ticket class for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="ticketClassId">The unique identifier of the ticket class.</param>
    /// <param name="request">The request body containing updated ticket class fields.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="TicketClass"/>, or <see langword="null"/>.</returns>
    Task<TicketClass?> UpdateTicketClassAsync(string eventId, string ticketClassId, TicketClass request, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of all ticket classes for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="TicketClassListResponse"/> containing the page of ticket classes, or <see langword="null"/>.</returns>
    Task<TicketClassListResponse?> ListTicketClassesByEventAsync(string eventId, string? continuation = null, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of ticket classes that are currently on sale for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="TicketClassListResponse"/> containing the page of on-sale ticket classes, or <see langword="null"/>.</returns>
    Task<TicketClassListResponse?> ListTicketClassesForSaleAsync(string eventId, string? continuation = null, CancellationToken cancellationToken = default);

    // ── Ticket Groups ─────────────────────────────────────────────────────

    /// <summary>Returns a single ticket group by its unique identifier.</summary>
    /// <param name="ticketGroupId">The unique identifier of the ticket group.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="TicketGroup"/>, or <see langword="null"/> if not found.</returns>
    Task<TicketGroup?> GetTicketGroupAsync(string ticketGroupId, CancellationToken cancellationToken = default);

    /// <summary>Creates a new ticket group under an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="request">The request body describing the ticket group to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="TicketGroup"/>, or <see langword="null"/>.</returns>
    Task<TicketGroup?> CreateTicketGroupAsync(string organizationId, TicketGroup request, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing ticket group.</summary>
    /// <param name="ticketGroupId">The unique identifier of the ticket group.</param>
    /// <param name="request">The request body containing updated ticket group fields.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="TicketGroup"/>, or <see langword="null"/>.</returns>
    Task<TicketGroup?> UpdateTicketGroupAsync(string ticketGroupId, TicketGroup request, CancellationToken cancellationToken = default);

    /// <summary>Adds a ticket class from an event to a ticket group.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="ticketClassId">The unique identifier of the ticket class to add.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task AddTicketClassToGroupAsync(string organizationId, string eventId, string ticketClassId, CancellationToken cancellationToken = default);

    /// <summary>Returns all ticket groups belonging to an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An array of <see cref="TicketGroup"/> objects, or <see langword="null"/>.</returns>
    Task<TicketGroup[]?> ListTicketGroupsByOrganizationAsync(string organizationId, CancellationToken cancellationToken = default);

    /// <summary>Permanently deletes a ticket group.</summary>
    /// <param name="ticketGroupId">The unique identifier of the ticket group.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task DeleteTicketGroupAsync(string ticketGroupId, CancellationToken cancellationToken = default);

    // ── Venues ────────────────────────────────────────────────────────────

    /// <summary>Returns a single venue by its unique identifier.</summary>
    /// <param name="venueId">The unique identifier of the venue.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Venue"/>, or <see langword="null"/> if not found.</returns>
    Task<Venue?> GetVenueAsync(string venueId, CancellationToken cancellationToken = default);

    /// <summary>Creates a new venue under an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="request">The request body describing the venue to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="Venue"/>, or <see langword="null"/>.</returns>
    Task<Venue?> CreateVenueAsync(string organizationId, Venue request, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing venue.</summary>
    /// <param name="venueId">The unique identifier of the venue.</param>
    /// <param name="request">The request body containing updated venue fields.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="Venue"/>, or <see langword="null"/>.</returns>
    Task<Venue?> UpdateVenueAsync(string venueId, Venue request, CancellationToken cancellationToken = default);

    /// <summary>Returns a paged list of venues belonging to an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="continuation">An opaque continuation token returned by a previous paged response; omit for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="VenueListResponse"/> containing the page of venues, or <see langword="null"/>.</returns>
    Task<VenueListResponse?> ListVenuesByOrganizationAsync(string organizationId, string? continuation = null, CancellationToken cancellationToken = default);

    // ── Discounts ─────────────────────────────────────────────────────────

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

    // ── Categories & Formats ──────────────────────────────────────────────

    /// <summary>Returns a single event category by its unique identifier.</summary>
    /// <param name="categoryId">The unique identifier of the category.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Category"/>, or <see langword="null"/> if not found.</returns>
    Task<Category?> GetCategoryAsync(string categoryId, CancellationToken cancellationToken = default);

    /// <summary>Returns a single event subcategory by its unique identifier.</summary>
    /// <param name="subcategoryId">The unique identifier of the subcategory.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Subcategory"/>, or <see langword="null"/> if not found.</returns>
    Task<Subcategory?> GetSubcategoryAsync(string subcategoryId, CancellationToken cancellationToken = default);

    /// <summary>Returns all available event categories.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="CategoryListResponse"/> containing all categories, or <see langword="null"/>.</returns>
    Task<CategoryListResponse?> ListCategoriesAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns all available event subcategories.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="CategoryListResponse"/> containing all subcategories, or <see langword="null"/>.</returns>
    Task<CategoryListResponse?> ListSubcategoriesAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns a single event format by its unique identifier.</summary>
    /// <param name="formatId">The unique identifier of the format.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Format"/>, or <see langword="null"/> if not found.</returns>
    Task<Format?> GetFormatAsync(string formatId, CancellationToken cancellationToken = default);

    /// <summary>Returns all available event formats.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="FormatListResponse"/> containing all formats, or <see langword="null"/>.</returns>
    Task<FormatListResponse?> ListFormatsAsync(CancellationToken cancellationToken = default);

    // ── Questions (Canned & Custom) ───────────────────────────────────────

    /// <summary>Returns all canned (pre-defined) questions for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="QuestionListResponse"/> containing the canned questions, or <see langword="null"/>.</returns>
    Task<QuestionListResponse?> ListCannedQuestionsAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Returns a single canned question for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="questionId">The unique identifier of the canned question.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="CannedQuestion"/>, or <see langword="null"/> if not found.</returns>
    Task<CannedQuestion?> GetCannedQuestionAsync(string eventId, string questionId, CancellationToken cancellationToken = default);

    /// <summary>Creates a new canned question for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body describing the canned question to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="CannedQuestion"/>, or <see langword="null"/>.</returns>
    Task<CannedQuestion?> CreateCannedQuestionAsync(string eventId, CannedQuestion request, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing canned question for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="questionId">The unique identifier of the canned question.</param>
    /// <param name="request">The request body containing updated canned question fields.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="CannedQuestion"/>, or <see langword="null"/>.</returns>
    Task<CannedQuestion?> UpdateCannedQuestionAsync(string eventId, string questionId, CannedQuestion request, CancellationToken cancellationToken = default);

    /// <summary>Permanently deletes a canned question from an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="questionId">The unique identifier of the canned question.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task DeleteCannedQuestionAsync(string eventId, string questionId, CancellationToken cancellationToken = default);

    /// <summary>Returns all custom questions for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="QuestionListResponse"/> containing the custom questions, or <see langword="null"/>.</returns>
    Task<QuestionListResponse?> ListCustomQuestionsAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Creates a new custom question for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body describing the custom question to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="Question"/>, or <see langword="null"/>.</returns>
    Task<Question?> CreateCustomQuestionAsync(string eventId, Question request, CancellationToken cancellationToken = default);

    /// <summary>Returns a single custom question for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="questionId">The unique identifier of the custom question.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Question"/>, or <see langword="null"/> if not found.</returns>
    Task<Question?> GetCustomQuestionAsync(string eventId, string questionId, CancellationToken cancellationToken = default);

    /// <summary>Permanently deletes a custom question from an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="questionId">The unique identifier of the custom question.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task DeleteCustomQuestionAsync(string eventId, string questionId, CancellationToken cancellationToken = default);

    // ── Webhooks ──────────────────────────────────────────────────────────

    /// <summary>Creates a new webhook subscription for an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="request">The request body describing the webhook to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="Webhook"/>, or <see langword="null"/>.</returns>
    Task<Webhook?> CreateWebhookAsync(string organizationId, Webhook request, CancellationToken cancellationToken = default);

    /// <summary>Returns all webhook subscriptions for an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="WebhookListResponse"/> containing the webhooks, or <see langword="null"/>.</returns>
    Task<WebhookListResponse?> ListWebhooksByOrganizationAsync(string organizationId, CancellationToken cancellationToken = default);

    /// <summary>Permanently deletes a webhook subscription.</summary>
    /// <param name="webhookId">The unique identifier of the webhook.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task DeleteWebhookAsync(string webhookId, CancellationToken cancellationToken = default);

    // ── Display Settings & Ticket Buyer Settings ──────────────────────────

    /// <summary>Returns the display settings for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="DisplaySettings"/>, or <see langword="null"/> if not found.</returns>
    Task<DisplaySettings?> GetDisplaySettingsAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Updates the display settings for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body containing updated display settings.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="DisplaySettings"/>, or <see langword="null"/>.</returns>
    Task<DisplaySettings?> UpdateDisplaySettingsAsync(string eventId, DisplaySettings request, CancellationToken cancellationToken = default);

    /// <summary>Returns the ticket buyer settings for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="TicketBuyerSettings"/>, or <see langword="null"/> if not found.</returns>
    Task<TicketBuyerSettings?> GetTicketBuyerSettingsAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Updates the ticket buyer settings for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body containing updated ticket buyer settings.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The updated <see cref="TicketBuyerSettings"/>, or <see langword="null"/>.</returns>
    Task<TicketBuyerSettings?> UpdateTicketBuyerSettingsAsync(string eventId, TicketBuyerSettings request, CancellationToken cancellationToken = default);

    // ── Inventory Tiers & Capacity ────────────────────────────────────────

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
    Task<CapacityTier?> UpdateCapacityTierAsync(string eventId, CapacityTier request, CancellationToken cancellationToken = default);

    // ── Structured Content ────────────────────────────────────────────────

    /// <summary>Returns the published structured content page for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="StructuredContentPage"/>, or <see langword="null"/> if not found.</returns>
    Task<StructuredContentPage?> GetStructuredContentAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Returns the draft (edit) version of the structured content page for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The draft <see cref="StructuredContentPage"/>, or <see langword="null"/> if not found.</returns>
    Task<StructuredContentPage?> GetStructuredContentEditAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Saves a versioned structured content page for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="version">The version number of the structured content schema.</param>
    /// <param name="request">The request body containing the structured content page data.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The saved <see cref="StructuredContentPage"/>, or <see langword="null"/>.</returns>
    Task<StructuredContentPage?> SetStructuredContentAsync(string eventId, int version, StructuredContentPage request, CancellationToken cancellationToken = default);

    // ── Event Teams ───────────────────────────────────────────────────────

    /// <summary>Returns all teams for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="TeamListResponse"/> containing the teams, or <see langword="null"/>.</returns>
    Task<TeamListResponse?> ListTeamsByEventAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Returns a single team for an event by its unique identifier.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="teamId">The unique identifier of the team.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="EventTeam"/>, or <see langword="null"/> if not found.</returns>
    Task<EventTeam?> GetTeamByIdAsync(string eventId, string teamId, CancellationToken cancellationToken = default);

    /// <summary>Returns all attendees belonging to a specific team.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="teamId">The unique identifier of the team.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="AttendeeListResponse"/> containing the team's attendees, or <see langword="null"/>.</returns>
    Task<AttendeeListResponse?> ListAttendeesByTeamAsync(string eventId, string teamId, CancellationToken cancellationToken = default);

    /// <summary>Creates a new team for an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body describing the team to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="EventTeam"/>, or <see langword="null"/>.</returns>
    Task<EventTeam?> CreateTeamAsync(string eventId, EventTeam request, CancellationToken cancellationToken = default);

    /// <summary>Verifies whether a supplied password matches a team's password.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="teamId">The unique identifier of the team.</param>
    /// <param name="password">The password to verify.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns><see langword="true"/> if the password is correct; <see langword="false"/> otherwise.</returns>
    Task<bool> VerifyTeamPasswordAsync(string eventId, string teamId, string password, CancellationToken cancellationToken = default);

    /// <summary>Searches for teams within an event by name or keyword.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="term">The search term to filter teams by.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="TeamListResponse"/> containing matching teams, or <see langword="null"/>.</returns>
    Task<TeamListResponse?> SearchTeamsAsync(string eventId, string term, CancellationToken cancellationToken = default);

    // ── Organization Members & Roles ──────────────────────────────────────

    /// <summary>Returns all members of an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An array of <see cref="OrganizationMember"/> objects, or <see langword="null"/>.</returns>
    Task<OrganizationMember[]?> ListOrganizationMembersAsync(string organizationId, CancellationToken cancellationToken = default);

    /// <summary>Returns all roles defined within an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An array of <see cref="Role"/> objects, or <see langword="null"/>.</returns>
    Task<Role[]?> ListOrganizationRolesAsync(string organizationId, CancellationToken cancellationToken = default);

    // ── Media ─────────────────────────────────────────────────────────────

    /// <summary>Returns a media image by its unique identifier, optionally resized.</summary>
    /// <param name="mediaId">The unique identifier of the media item.</param>
    /// <param name="width">Optional desired width in pixels.</param>
    /// <param name="height">Optional desired height in pixels.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="Image"/>, or <see langword="null"/> if not found.</returns>
    Task<Image?> GetMediaAsync(string mediaId, int? width = null, int? height = null, CancellationToken cancellationToken = default);

    /// <summary>Initiates a media upload session for the given media type.</summary>
    /// <param name="mediaType">The type of media to upload (e.g. <c>image-event-logo</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="Image"/> containing the upload token and instructions, or <see langword="null"/>.</returns>
    Task<Image?> InitiateMediaUploadAsync(string mediaType, CancellationToken cancellationToken = default);

    /// <summary>Returns the status of a pending media upload by its upload token.</summary>
    /// <param name="uploadToken">The token identifying the upload session.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="Image"/> representing the upload status, or <see langword="null"/>.</returns>
    Task<Image?> GetMediaUploadStatusAsync(string uploadToken, CancellationToken cancellationToken = default);

    // ── Reports ───────────────────────────────────────────────────────────

    /// <summary>Returns a sales report for an organization, optionally scoped to a single event.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="eventId">Optional unique identifier of a specific event to scope the report to.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The raw JSON response string as returned by the Eventbrite API, or <see langword="null"/>.</returns>
    Task<string?> GetSalesReportAsync(string organizationId, string? eventId = null, CancellationToken cancellationToken = default);

    /// <summary>Returns an attendee report for an organization, optionally scoped to a single event.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="eventId">Optional unique identifier of a specific event to scope the report to.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The raw JSON response string as returned by the Eventbrite API, or <see langword="null"/>.</returns>
    Task<string?> GetAttendeeReportAsync(string organizationId, string? eventId = null, CancellationToken cancellationToken = default);

    // ── Pricing ───────────────────────────────────────────────────────────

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

    // ── Miscellaneous ─────────────────────────────────────────────────────

    /// <summary>Returns the long-form description of an event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A <see cref="MultipartText"/> containing the HTML and plain-text description, or <see langword="null"/>.</returns>
    Task<MultipartText?> GetEventDescriptionAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Returns the series definition for a recurring event series.</summary>
    /// <param name="seriesId">The unique identifier of the event series.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The <see cref="EventSeriesDate"/> for the series, or <see langword="null"/> if not found.</returns>
    Task<EventSeriesDate?> GetEventSeriesAsync(string seriesId, CancellationToken cancellationToken = default);

    /// <summary>Creates a schedule for a recurring event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">An object containing the schedule parameters.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    Task CreateEventScheduleAsync(string eventId, object request, CancellationToken cancellationToken = default);

    /// <summary>Returns the payout balance for a specific event within an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The raw JSON response string as returned by the Eventbrite API, or <see langword="null"/>.</returns>
    Task<string?> GetBalanceAsync(string organizationId, string eventId, CancellationToken cancellationToken = default);

    /// <summary>Returns seat maps belonging to an organization, optionally filtered by venue.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="venueId">Optional unique identifier of a venue to filter seat maps by.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An array of <see cref="SeatMap"/> objects, or <see langword="null"/>.</returns>
    Task<SeatMap[]?> ListSeatMapsByOrganizationAsync(string organizationId, string? venueId = null, CancellationToken cancellationToken = default);

    /// <summary>Creates a seat map for a specific event.</summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="request">The request body describing the seat map to create.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created <see cref="SeatMap"/>, or <see langword="null"/>.</returns>
    Task<SeatMap?> CreateSeatMapForEventAsync(string eventId, SeatMap request, CancellationToken cancellationToken = default);

    /// <summary>Returns text overrides for an organization, optionally scoped by locale or event.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="locale">Optional BCP 47 locale code to filter overrides by (e.g. <c>en_US</c>).</param>
    /// <param name="eventId">Optional unique identifier of a specific event to scope overrides to.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The raw JSON response string as returned by the Eventbrite API, or <see langword="null"/>.</returns>
    Task<string?> GetTextOverridesAsync(string organizationId, string? locale = null, string? eventId = null, CancellationToken cancellationToken = default);

    /// <summary>Creates or replaces text overrides for an organization.</summary>
    /// <param name="organizationId">The unique identifier of the organization.</param>
    /// <param name="request">An object containing the text override definitions.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The raw JSON response string as returned by the Eventbrite API, or <see langword="null"/>.</returns>
    Task<string?> CreateTextOverridesAsync(string organizationId, object request, CancellationToken cancellationToken = default);
}
