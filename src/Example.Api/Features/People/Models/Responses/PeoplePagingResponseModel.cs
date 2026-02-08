using Example.Domain.Abstractions.Repositories.Interfaces;

namespace Example.Api.Features.People.Models.Responses;

/// <summary>
/// Represents a paging response with mapped people results.
/// </summary>
/// <param name="pageResults">The paging metadata source.</param>
/// <param name="people">The mapped people to include in the response.</param>
public class PeoplePagingResponseModel(
    IPageResults pageResults,
    IEnumerable<PersonResponseModel> people) : IPageResults<PersonResponseModel>
{
    /// <inheritdoc />
    public int CurrentPage { get; } = pageResults.CurrentPage;

    /// <inheritdoc />
    public int PageSize { get; } = pageResults.PageSize;

    /// <inheritdoc />
    public int PageCount { get; } = pageResults.PageCount;

    /// <inheritdoc />
    public List<PersonResponseModel> Results { get; } = people.ToList();
}