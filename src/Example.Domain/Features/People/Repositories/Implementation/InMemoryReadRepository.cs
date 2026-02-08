using Example.Domain.Abstractions.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Models;
using Microsoft.Extensions.Logging;

namespace Example.Domain.Features.People.Repositories.Implementation;

/// <summary>
/// In-memory read-only repository for people.
/// </summary>
public class InMemoryReadRepository(ILogger<InMemoryReadRepository> logger) : IPeopleReadRepository
{
    /// <inheritdoc />
    public async Task<List<Person>> Scroll(
        int? rowId,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var data = InMemoryPeopleDataStore.People.Values
            .Where(p => rowId is null || p.RowId > rowId)
            .OrderBy(p => p.RowId)
            .Take(pageSize)
            .ToList();

        return await Task.FromResult(data);
    }

    /// <inheritdoc />
    public Task<PagingPeople> Page(
        IPageParameters parameters,
        CancellationToken cancellationToken = default)
    {
        var pageSize = parameters.PageSize <= 0 ? 10 : parameters.PageSize;

        var startIndex = (parameters.PageNumber - 1) * pageSize;
        var data = InMemoryPeopleDataStore.People.Values.OrderBy(p => p.RowId).Skip(startIndex).Take(pageSize).ToList();
        var totalPages = (int)Math.Ceiling((double)InMemoryPeopleDataStore.People.Count / pageSize);

        InMemoryReadRepositoryLogger.LogPagedRecords(
            logger,
            data.Count,
            parameters.PageNumber,
            parameters.PageSize);

        return Task.FromResult(new PagingPeople
        {
            CurrentPage = parameters.PageNumber,
            PageSize = pageSize,
            PageCount = totalPages,
            Results = data
        });
    }

    /// <inheritdoc />
    public Task<Person?> RetrieveById(
        Guid key,
        CancellationToken cancellationToken = default)
    {
        if (InMemoryPeopleDataStore.People.TryGetValue(key, out var existingPerson))
        {
            InMemoryReadRepositoryLogger.LogFound(
                logger,
                key);
            return Task.FromResult<Person?>(existingPerson);
        }

        InMemoryReadRepositoryLogger.LogNotFound(
            logger,
            key);
        return Task.FromResult<Person?>(null);
    }

    /// <inheritdoc />
    public Task<Person?> RetrieveById(
        string key,
        CancellationToken cancellationToken = default)
    {
        var person = InMemoryPeopleDataStore.People.Values
            .FirstOrDefault(p => p.GovernmentId == key);

        if (person is null)
        {
            InMemoryReadRepositoryLogger.LogNotFound(
                logger,
                key);
            return Task.FromResult<Person?>(null);
        }

        InMemoryReadRepositoryLogger.LogFound(
            logger,
            key);
        return Task.FromResult<Person?>(person);
    }
}