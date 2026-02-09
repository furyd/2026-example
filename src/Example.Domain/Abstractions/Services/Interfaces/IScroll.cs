using OneOf;

namespace Example.Domain.Abstractions.Services.Interfaces;

public interface IScroll<TModel>
{
    /// <summary>
    /// Retrieves a scrolling page of items.
    /// </summary>
    /// <param name="pageSize">The number of items per page.</param>
    /// <param name="token">The continuation token from the previous page.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    Task<OneOf<TModel, Exception>> Scroll(int pageSize, string? token = null, CancellationToken cancellationToken = default);
}