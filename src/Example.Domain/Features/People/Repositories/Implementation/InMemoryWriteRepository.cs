using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Models;
using Microsoft.Extensions.Logging;

namespace Example.Domain.Features.People.Repositories.Implementation;

/// <summary>
/// In-memory write repository for people.
/// </summary>
public class InMemoryWriteRepository(ILogger<InMemoryWriteRepository> logger) : IPeopleWriteRepository
{
    /// <inheritdoc />
    public Task<Guid?> Create(
        IPerson model,
        CancellationToken cancellationToken = default)
    {
        var id = Guid.NewGuid();
        var rowId = Interlocked.Increment(ref InMemoryPeopleDataStore.RowId);

        if (InMemoryPeopleDataStore.People.TryAdd(
            id,
            Person.Create(
                rowId,
                id,
                model)))
        {
            InMemoryWriteRepositoryLogger.LogCreationSuccess(
                logger,
                id);
            return Task.FromResult<Guid?>(id);
        }

        InMemoryWriteRepositoryLogger.LogCreationFailure(
            logger);
        return Task.FromResult<Guid?>(null);
    }

    /// <inheritdoc />
    public Task Update(
        Guid key,
        IPerson model,
        CancellationToken cancellationToken = default)
    {
        if (!InMemoryPeopleDataStore.People.TryGetValue(key, out var existingPerson))
        {
            InMemoryWriteRepositoryLogger.LogAttemptToUpdateNonExistentPerson(
                logger,
                key);
            return Task.CompletedTask;
        }

        InMemoryWriteRepositoryLogger.LogUpdatePerson(
            logger,
            key);

        existingPerson.GivenName = model.GivenName;
        existingPerson.FamilyName = model.FamilyName;
        existingPerson.GovernmentId = model.GovernmentId;
        existingPerson.LastUpdatedAt = DateTime.UtcNow;

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task Delete(
        Guid key,
        CancellationToken cancellationToken = default)
    {
        if (!InMemoryPeopleDataStore.People.TryGetValue(key, out _))
        {
            InMemoryWriteRepositoryLogger.LogAttemptToDeleteNonExistentPerson(
                logger,
                key);
            return Task.CompletedTask;
        }

        InMemoryWriteRepositoryLogger.LogDeletePerson(
            logger,
            key);

        InMemoryPeopleDataStore.People.TryRemove(key, out _);
        return Task.CompletedTask;
    }
}