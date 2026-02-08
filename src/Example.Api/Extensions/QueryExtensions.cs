using Example.Api.Constants;

namespace Example.Api.Extensions;

/// <summary>
/// Extension methods for reading paging parameters from the query string.
/// </summary>
internal static class QueryExtensions
{
    extension(IQueryCollection query)
    {
        /// <summary>
        /// Gets the page number from the query string, defaulting to 1 when absent or invalid.
        /// </summary>
        internal int PageNumber()
        {
            var pageNumberValues = query[QueryStrings.PageNumber];

                return int.TryParse(
                    pageNumberValues.FirstOrDefault(),
                    out var pageNumber)
                ? pageNumber
                : 1;
        }

        /// <summary>
        /// Gets the page size from the query string, or null when absent or invalid.
        /// </summary>
        internal int? PageSize()
        {
            var pageSizeValues = query[QueryStrings.PageSize];

            return int.TryParse(
                    pageSizeValues.FirstOrDefault(),
                    out var pageSize)
                ? pageSize
                : null;
        }
    }
}