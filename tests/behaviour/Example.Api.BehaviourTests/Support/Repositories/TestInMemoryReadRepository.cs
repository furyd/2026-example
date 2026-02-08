using Example.Domain.Abstractions.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Models;

namespace Example.Api.BehaviourTests.Support.Repositories;

/// <summary>
/// In-memory read repository for integration tests.
/// </summary>
internal sealed class TestInMemoryReadRepository : IPeopleReadRepository
{
    private readonly TestPeopleDataStore _store;

    /// <summary>
    /// Initializes a new instance of the repository.
    /// </summary>
    /// <param name="store">The backing in-memory store.</param>
    public TestInMemoryReadRepository(TestPeopleDataStore store)
    {
        _store = store;
        _store.Seed();
    }

    /// <inheritdoc />
    public Task<List<Person>> Scroll(int? rowId, int pageSize, CancellationToken cancellationToken = default)
    {
        var data = _store.People.Values
            .Where(person => rowId is null || person.RowId > rowId)
            .OrderBy(person => person.RowId)
            .Take(pageSize)
            .ToList();

        return Task.FromResult(data);
    }

    /// <inheritdoc />
    public Task<PagingPeople> Page(IPageParameters parameters, CancellationToken cancellationToken = default)
    {
        var startIndex = (parameters.PageNumber - 1) * parameters.PageSize;
        var data = _store.People.Values
            .OrderBy(person => person.RowId)
            .Skip(startIndex)
            .Take(parameters.PageSize)
            .ToList();
        var totalPages = (int)Math.Ceiling((double)_store.People.Count / parameters.PageSize);

        return Task.FromResult(new PagingPeople
        {
            CurrentPage = parameters.PageNumber,
            PageSize = parameters.PageSize,
            PageCount = totalPages,
            Results = data
        });
    }

    /// <inheritdoc />
    public Task<Person?> RetrieveById(Guid key, CancellationToken cancellationToken = default)
    {
        return _store.People.TryGetValue(key, out var existingPerson)
            ? Task.FromResult<Person?>(existingPerson)
            : Task.FromResult<Person?>(null);
    }

    /// <inheritdoc />
    public Task<Person?> RetrieveById(string key, CancellationToken cancellationToken = default)
    {
        var person = _store.People.Values.FirstOrDefault(existingPerson => existingPerson.GovernmentId == key);

        if (person is null)
        {
            return Task.FromResult<Person?>(null);
        }

        return Task.FromResult<Person?>(person);
    }

}
