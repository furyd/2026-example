using OneOf;

namespace Example.Domain.Abstractions.Services.Interfaces;

public interface ICreate<in TModel>
{
    /// <summary>
    /// Creates a new item and returns the new identifier or an error.
    /// </summary>
    /// <param name="model">The data to create.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    Task<OneOf<Guid?, Exception>> Create(TModel model, CancellationToken cancellationToken);
}