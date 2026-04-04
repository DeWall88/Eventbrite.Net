using Eventbrite.Models;

namespace Eventbrite.Services;

/// <summary>
/// Marker interface for the Eventbrite service that authenticates via a static private token.
/// All domain endpoint methods are inherited from <see cref="IEventbriteApiService"/>.
/// </summary>
public interface IPrivateAuthenticatedService : IEventbriteApiService
{
}
