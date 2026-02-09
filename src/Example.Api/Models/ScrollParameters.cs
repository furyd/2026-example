using Example.Api.Constants;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;

namespace Example.Api.Models;

/// <summary>
/// Represents scrolling parameters from the API.
/// </summary>
/// <param name="PageSize">The number of items per page.</param>
/// <param name="Token">The protected continuation token from a prior response.</param>
[ExcludeFromCodeCoverage]
public record ScrollParameters([FromQuery(Name = QueryStrings.PageSize)] int PageSize = 10, [FromHeader(Name = Headers.ScrollToken)] string? Token = null);