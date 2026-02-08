namespace Example.Domain.Abstractions.Repositories.Interfaces;

/// <summary>
/// Represents paged results with metadata about available pages.
/// </summary>
/// <typeparam name="TModel">The type of entities in the results.</typeparam>
public interface IPageResults<TModel> : IPageResults
{
    /// <summary>
    /// Gets or sets the list of results for the current page.
    /// </summary>
    List<TModel> Results { get; }
}

/// <summary>
/// Represents paged results with metadata about available pages.
/// </summary>
public interface IPageResults
{
    /// <summary>
    /// Gets or sets the current page number.
    /// </summary>
    public int CurrentPage { get; }

    /// <summary>
    /// Gets or sets the page size requested.
    /// </summary>
    public int PageSize { get; }

    /// <summary>
    /// Gets or sets the total number of pages for that size.
    /// </summary>
    int PageCount { get; }
}