using OneOf;

namespace Example.Domain.Abstractions.Services.Interfaces;

public interface IPage<TModel>
{
    /// <summary>
    /// Retrieves a page of items with paging metadata.
    /// </summary>
    /// <param name="pageNumber">The page number to request.</param>
    /// <param name="pageSize">The number of items per page.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    Task<OneOf<TModel, Exception>> Page(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}