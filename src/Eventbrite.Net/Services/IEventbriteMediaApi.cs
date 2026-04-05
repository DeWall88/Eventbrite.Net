using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Media endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteMediaApi
{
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
}
