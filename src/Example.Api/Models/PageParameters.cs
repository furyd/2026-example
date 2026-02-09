using System.Diagnostics.CodeAnalysis;
using Example.Api.Constants;
using Example.Domain.Abstractions.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Example.Api.Models;

/// <summary>
/// Represents paging parameters from the API.
/// </summary>
/// <param name="PageNumber">The requested page number.</param>
/// <param name="PageSize">The number of items per page.</param>
[ExcludeFromCodeCoverage]
public record PageParameters([FromQuery(Name = QueryStrings.PageNumber)] int PageNumber = 1, [FromQuery(Name = QueryStrings.PageSize)] int PageSize = 10) : IPageParameters;