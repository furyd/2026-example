namespace Example.Domain.Abstractions.Repositories.Interfaces;

/// <summary>
/// Defines a contract for creating a new entity in the repository.
/// </summary>
/// <typeparam name="TKey">The type of the entity's key.</typeparam>
/// <typeparam name="TModel">The type of the model to create.</typeparam>
public interface ICreate<TKey, in TModel>
{
    /// <summary>
    /// Creates a new entity in the repository.
    /// </summary>
    /// <param name="model">The model containing the data for the new entity.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>The key of the newly created entity.</returns>
    Task<TKey> Create(
        TModel model,
        CancellationToken cancellationToken = default);
}
