using OneOf;
using OneOf.Types;

namespace Example.Domain.Abstractions.Services.Interfaces;

public interface IUpdate<in TModel>
{
    /// <summary>
    /// Updates an existing item and returns success or an error.
    /// </summary>
    /// <param name="id">The identifier of the person to update.</param>
    /// <param name="model">The new data.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    Task<OneOf<None, Exception>> Update(Guid id, TModel model, CancellationToken cancellationToken);
}