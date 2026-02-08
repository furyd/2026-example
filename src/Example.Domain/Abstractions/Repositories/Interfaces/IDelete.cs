namespace Example.Domain.Abstractions.Repositories.Interfaces;

/// <summary>
/// Defines a contract for deleting an entity from the repository.
/// </summary>
/// <typeparam name="TKey">The type of the entity's key.</typeparam>
public interface IDelete<in TKey>
{
    /// <summary>
    /// Deletes an entity from the repository.
    /// </summary>
    /// <param name="key">The key of the entity to delete.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task Delete(
        TKey key,
        CancellationToken cancellationToken = default);
}