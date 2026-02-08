using Example.Api.Constants;
using Example.Api.Extensions;
using Example.Domain.Abstractions.Repositories.Interfaces;
using Microsoft.Extensions.Primitives;
using Microsoft.Net.Http.Headers;

namespace Example.Api.CustomResults;

/// <summary>
/// Writes paged results with pagination link headers when applicable.
/// </summary>
internal sealed class PageResult<T> : IResult
{
    private readonly IPageResults<T> _pageResults;

    /// <summary>
    /// Creates a page result response.
    /// </summary>
    /// <param name="pageResults">The paged results to write.</param>
    internal static IResult Ok(IPageResults<T> pageResults)
        => new PageResult<T>(pageResults);

    private PageResult(IPageResults<T> pageResults)
    {
        _pageResults = pageResults;
    }

    /// <summary>
    /// Writes the response body and headers for the current page.
    /// </summary>
    /// <param name="httpContext">The current HTTP context.</param>
    public Task ExecuteAsync(HttpContext httpContext)
    {
        var response = _pageResults.Results;

        if (_pageResults.PageCount > 0)
        {
            var pageSize = httpContext.Request.Query.PageSize();
            var pageSizeSuffix = pageSize is null
                ? string.Empty
                : $"&{QueryStrings.PageSize}={pageSize}";

            var links = new List<string>();

            var root = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}{httpContext.Request.Path}";
            var currentPage = httpContext.Request.Query.PageNumber();

            links.Add($"<{root}?{QueryStrings.PageNumber}=1{pageSizeSuffix}>;rel=\"first\"");

            if (currentPage > 1)
            {
                links.Add($"<{root}?{QueryStrings.PageNumber}={currentPage - 1}{pageSizeSuffix}>;rel=\"prev\"");
            }

            if (currentPage < _pageResults.PageCount)
            {
                links.Add($"<{root}?{QueryStrings.PageNumber}={currentPage + 1}{pageSizeSuffix}>;rel=\"next\"");
            }

            links.Add($"<{root}?{QueryStrings.PageNumber}={_pageResults.PageCount}{pageSizeSuffix}>;rel=\"last\"");

            httpContext.Response.Headers.Append(
                HeaderNames.Link,
                new StringValues(links.ToArray()));

        }

        if (response.Count == 0)
        {
            httpContext.Response.StatusCode = StatusCodes.Status204NoContent;
            return Task.CompletedTask;
        }

        httpContext.Response.StatusCode = StatusCodes.Status200OK;
        httpContext.Response.ContentType = System.Net.Mime.MediaTypeNames.Application.Json;
        return httpContext.Response.WriteAsJsonAsync(
            _pageResults.Results);
    }
}