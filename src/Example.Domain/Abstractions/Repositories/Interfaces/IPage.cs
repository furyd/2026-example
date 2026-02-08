namespace Example.Domain.Abstractions.Repositories.Interfaces;

/// <summary>
/// Defines a contract for scrolling through paginated data.
/// </summary>
/// <typeparam name="TModel">The type of scroll results containing data and continuation token.</typeparam>
public interface IPage<TModel>
{
    /// <summary>
    /// Pages through data using pagination parameters.
    /// </summary>
    /// <param name="parameters">The object holding the paging parameters.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>A task representing the scroll results with data and next token.</returns>
    Task<TModel> Page(
        IPageParameters parameters,
        CancellationToken cancellationToken = default);
}