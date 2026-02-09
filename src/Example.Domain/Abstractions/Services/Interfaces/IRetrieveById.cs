namespace Example.Domain.Abstractions.Services.Interfaces;

public interface IRetrieveById<in TKey, TModel>
{
    /// <summary>
    /// Retrieves an item by their identifier.
    /// </summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    Task<TModel?> RetrieveById(TKey id, CancellationToken cancellationToken);
}