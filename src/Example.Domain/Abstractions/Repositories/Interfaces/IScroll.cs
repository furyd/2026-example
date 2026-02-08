namespace Example.Domain.Abstractions.Repositories.Interfaces;

/// <summary>
/// Defines a contract for scrolling through paginated data.
/// </summary>
/// <typeparam name="TModel">The type of scroll results containing data and continuation token.</typeparam>
public interface IScroll<TModel>
{
    /// <summary>
    /// Scrolls through data using pagination parameters.
    /// </summary>
    /// <param name="rowId">The id of the last scroll item.</param>
    /// <param name="pageSize">The size of the scrolling page to return.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>A task representing the scroll results with data and next token.</returns>
    Task<List<TModel>> Scroll(
        int? rowId,
        int pageSize,
        CancellationToken cancellationToken = default);
}
