namespace Example.Domain.Abstractions.Repositories.Interfaces;

/// <summary>
/// Represents paginated results with a continuation token for scrolling through large datasets.
/// </summary>
/// <typeparam name="TModel">The type of entities in the results.</typeparam>
public interface IScrollResults<TModel>
{
    /// <summary>
    /// Gets the list of results for the current page.
    /// </summary>
    List<TModel> Results { get; }

    /// <summary>
    /// Gets the continuation token for retrieving the next page.
    /// </summary>
    string? Token { get; }
}
