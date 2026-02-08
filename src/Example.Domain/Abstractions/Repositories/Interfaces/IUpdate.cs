namespace Example.Domain.Abstractions.Repositories.Interfaces;

/// <summary>
/// Defines a contract for updating an existing entity in the repository.
/// </summary>
/// <typeparam name="TKey">The type of the entity's key.</typeparam>
/// <typeparam name="TModel">The type of the model to update.</typeparam>
public interface IUpdate<in TKey, in TModel>
{
    /// <summary>
    /// Updates an existing entity in the repository.
    /// </summary>
    /// <param name="key">The key of the entity to update.</param>
    /// <param name="model">The model containing the updated data.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task Update(
        TKey key,
        TModel model,
        CancellationToken cancellationToken = default);
}