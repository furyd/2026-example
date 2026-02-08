using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Models;

namespace Example.Api.BehaviourTests.Support.Repositories;

/// <summary>
/// In-memory write repository for integration tests.
/// </summary>
internal sealed class TestInMemoryWriteRepository : IPeopleWriteRepository
{
    private readonly TestPeopleDataStore _store;

    /// <summary>
    /// Initializes a new instance of the repository.
    /// </summary>
    /// <param name="store">The backing in-memory store.</param>
    public TestInMemoryWriteRepository(TestPeopleDataStore store)
    {
        _store = store;
        _store.Seed();
    }

    /// <inheritdoc />
    public Task<Guid?> Create(IPerson model, CancellationToken cancellationToken = default)
    {
        var id = Guid.NewGuid();
        var person = new Person
        {
            RowId = _store.GetNextRowId(),
            Id = id,
            GivenName = model.GivenName,
            FamilyName = model.FamilyName,
            GovernmentId = model.GovernmentId,
            CreatedAt = DateTime.UtcNow,
            LastUpdatedAt = DateTime.UtcNow
        };

        var added = _store.People.TryAdd(id, person);
        return Task.FromResult<Guid?>(added ? id : null);
    }

    /// <inheritdoc />
    public Task Update(Guid key, IPerson model, CancellationToken cancellationToken = default)
    {
        if (!_store.People.TryGetValue(key, out var existingPerson))
        {
            return Task.CompletedTask;
        }

        existingPerson.GivenName = model.GivenName;
        existingPerson.FamilyName = model.FamilyName;
        existingPerson.GovernmentId = model.GovernmentId;
        existingPerson.LastUpdatedAt = DateTime.UtcNow;

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task Delete(Guid key, CancellationToken cancellationToken = default)
    {
        _store.People.TryRemove(key, out _);
        return Task.CompletedTask;
    }
}
