namespace Example.Domain.Abstractions.Repositories.Interfaces;

/// <summary>
/// Defines parameters for paging through data.
/// </summary>
public interface IPageParameters
{
    /// <summary>
    /// Gets the number of items to return per page.
    /// </summary>
    int PageSize { get; }

    /// <summary>
    /// Gets the number of the page requested.
    /// </summary>
    int PageNumber { get; }
}