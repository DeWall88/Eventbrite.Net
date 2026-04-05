using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Canned and custom question endpoints exposed by the Eventbrite API.
/// </summary>
public interface IEventbriteQuestionsApi
{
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
}
