using Example.Domain.Features.People.Repositories.Interfaces;
using OneOf;
using OneOf.Types;

namespace Example.Domain.Features.People.Services.Interfaces;

/// <summary>
/// Provides domain-level operations for managing people.
/// </summary>
public interface IPeopleService
{
    /// <summary>
    /// Creates a new person and returns the new identifier or an error.
    /// </summary>
    /// <param name="person">The person data to create.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    Task<OneOf<Guid?, Exception>> Create(
        IPerson person,
        CancellationToken cancellationToken);

    /// <summary>
    /// Updates an existing person and returns success or an error.
    /// </summary>
    /// <param name="id">The identifier of the person to update.</param>
    /// <param name="person">The new person data.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    Task<OneOf<None, Exception>> Update(
        Guid id,
        IPerson person,
        CancellationToken cancellationToken);
}