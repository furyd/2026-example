using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Services.Interfaces;
using OneOf;
using OneOf.Types;

namespace Example.Api.BehaviourTests.Support.Services;

/// <summary>
/// Configurable people service used to return specific outcomes in tests.
/// </summary>
internal sealed class ConfigurablePeopleService : IPeopleService
{
    private readonly Func<IPerson, CancellationToken, Task<OneOf<Guid?, Exception>>> _createHandler;
    private readonly Func<Guid, IPerson, CancellationToken, Task<OneOf<None, Exception>>> _updateHandler;

    /// <summary>
    /// Initializes a new instance of the service with custom handlers.
    /// </summary>
    /// <param name="createHandler">The handler used for create operations.</param>
    /// <param name="updateHandler">The handler used for update operations.</param>
    public ConfigurablePeopleService(
        Func<IPerson, CancellationToken, Task<OneOf<Guid?, Exception>>> createHandler,
        Func<Guid, IPerson, CancellationToken, Task<OneOf<None, Exception>>> updateHandler)
    {
        _createHandler = createHandler;
        _updateHandler = updateHandler;
    }

    /// <inheritdoc />
    public Task<OneOf<Guid?, Exception>> Create(IPerson person, CancellationToken cancellationToken)
        => _createHandler(person, cancellationToken);

    /// <inheritdoc />
    public Task<OneOf<None, Exception>> Update(Guid id, IPerson person, CancellationToken cancellationToken)
        => _updateHandler(id, person, cancellationToken);
}
