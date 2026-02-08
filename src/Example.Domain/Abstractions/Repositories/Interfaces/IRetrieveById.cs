namespace Example.Domain.Abstractions.Repositories.Interfaces;

/// <summary>
/// Defines a contract for retrieving a single entity by its key.
/// </summary>
/// <typeparam name="TKey">The type of the entity's key.</typeparam>
/// <typeparam name="TModel">The type of the model to retrieve.</typeparam>
public interface IRetrieveById<in TKey, TModel>
{
    /// <summary>
    /// Retrieves a single entity by its key.
    /// </summary>
    /// <param name="key">The key of the entity to retrieve.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>The entity if found; otherwise, null.</returns>
    Task<TModel?> RetrieveById(
        TKey key,
        CancellationToken cancellationToken = default);
}