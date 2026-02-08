using System.Diagnostics.CodeAnalysis;
using Example.Domain.Abstractions.Repositories.Interfaces;

namespace Example.Domain.Features.People.Repositories.Models;

/// <summary>
/// Represents a page of people with paging metadata.
/// </summary>
[ExcludeFromCodeCoverage]
public class PagingPeople : IPageResults<Person>
{
    /// <inheritdoc />
    public required int CurrentPage { get; set; }

    /// <inheritdoc />
    public required int PageSize { get; set; }

    /// <inheritdoc />
    public required int PageCount { get; set; }

    /// <inheritdoc />
    public required List<Person> Results { get; set; }
}