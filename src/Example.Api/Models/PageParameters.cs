using System.Diagnostics.CodeAnalysis;
using Example.Domain.Abstractions.Repositories.Interfaces;

namespace Example.Api.Models;

/// <summary>
/// Represents paging parameters from the API.
/// </summary>
/// <param name="PageNumber">The requested page number.</param>
/// <param name="PageSize">The number of items per page.</param>
[ExcludeFromCodeCoverage]
public record PageParameters(int PageNumber, int PageSize) : IPageParameters;