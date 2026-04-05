using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Structured-content endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteStructuredContentApi
{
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
}
