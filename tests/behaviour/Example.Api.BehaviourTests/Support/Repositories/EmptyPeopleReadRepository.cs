using Example.Domain.Abstractions.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Models;

namespace Example.Api.BehaviourTests.Support.Repositories;

/// <summary>
/// Read repository that returns empty results for paging and scrolling.
/// </summary>
internal sealed class EmptyPeopleReadRepository : IPeopleReadRepository
{
    /// <inheritdoc />
    public Task<List<Person>> Scroll(int? rowId, int pageSize, CancellationToken cancellationToken = default)
        => Task.FromResult<List<Person>>([]);

    /// <inheritdoc />
    public Task<PagingPeople> Page(IPageParameters parameters, CancellationToken cancellationToken = default)
        => Task.FromResult(new PagingPeople { CurrentPage = parameters.PageNumber, PageSize = parameters.PageSize, PageCount = 0, Results = [] });

    /// <inheritdoc />
    public Task<Person?> RetrieveById(Guid key, CancellationToken cancellationToken = default)
        => Task.FromResult<Person?>(null);

    /// <inheritdoc />
    public Task<Person?> RetrieveById(string key, CancellationToken cancellationToken = default)
        => Task.FromResult<Person?>(null);
}
