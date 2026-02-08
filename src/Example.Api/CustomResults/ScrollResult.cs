using Example.Api.Constants;
using Example.Domain.Abstractions.Repositories.Interfaces;

namespace Example.Api.CustomResults;

/// <summary>
/// Writes scrolling results with a continuation token header.
/// </summary>
internal sealed class ScrollResult<T> : IResult
{
    private readonly IScrollResults<T> _results;

    /// <summary>
    /// Creates a scroll result response.
    /// </summary>
    /// <param name="results">The scroll results to write.</param>
    internal static IResult Ok(IScrollResults<T> results)
        => new ScrollResult<T>(results);

    private ScrollResult(IScrollResults<T> results)
    {
        _results = results;
    }

    /// <summary>
    /// Writes the response body and headers for the current scroll segment.
    /// </summary>
    /// <param name="httpContext">The current HTTP context.</param>
    public Task ExecuteAsync(HttpContext httpContext)
    {
        if (_results.Results.Count == 0)
        {
            httpContext.Response.StatusCode = StatusCodes.Status204NoContent;
            return Task.CompletedTask;
        }

        httpContext.Response.StatusCode = StatusCodes.Status200OK;
        httpContext.Response.ContentType = System.Net.Mime.MediaTypeNames.Application.Json;
        httpContext.Response.Headers.Append(
            Headers.ScrollToken,
            _results.Token);
        return httpContext.Response.WriteAsJsonAsync(
            _results.Results);
    }
}