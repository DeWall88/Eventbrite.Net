using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Webhook subscription endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteWebhooksApi
{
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
}
