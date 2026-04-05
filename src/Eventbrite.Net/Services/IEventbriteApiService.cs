using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Shared domain interface for all Eventbrite API endpoint methods.
/// </summary>
public interface IEventbriteApiService :
    IEventbriteUsersApi,
    IEventbriteEventsApi,
    IEventbriteAttendeesApi,
    IEventbriteOrdersApi,
    IEventbriteTicketClassesApi,
    IEventbriteTicketGroupsApi,
    IEventbriteVenuesApi,
    IEventbriteDiscountsApi,
    IEventbriteCategoriesFormatsApi,
    IEventbriteQuestionsApi,
    IEventbriteWebhooksApi,
    IEventbriteDisplaySettingsApi,
    IEventbriteInventoryCapacityApi,
    IEventbriteStructuredContentApi,
    IEventbriteTeamsApi,
    IEventbriteOrganizationMembersRolesApi,
    IEventbriteMediaApi,
    IEventbriteReportsApi,
    IEventbritePricingApi,
    IEventbriteMiscApi
{
}
