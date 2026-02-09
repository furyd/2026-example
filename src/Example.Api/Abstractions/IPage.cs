using Example.Api.Models;
using Example.Domain.Abstractions.Repositories.Interfaces;

namespace Example.Api.Abstractions;

public interface IPage<TPageResult, TOutput> where TPageResult : IPageResults<TOutput>
{
    /// <summary>
    /// Retrieves a page of items with paging metadata.
    /// </summary>
    /// <param name="parameters">The paging parameters.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    Task<TPageResult> Page(PageParameters parameters, CancellationToken cancellationToken = default);
}