using Example.Domain.Abstractions.Repositories.Interfaces;

namespace Example.Api.Features.People.Models.Responses;

/// <summary>
/// Represents a scrolling response with mapped people results.
/// </summary>
/// <param name="token">The continuation token for the next page.</param>
/// <param name="people">The mapped people to include in the response.</param>
public class PeopleScrollingResponseModel(
    string? token,
    IEnumerable<PersonResponseModel> people) : IScrollResults<PersonResponseModel>
{
    /// <inheritdoc />
    public List<PersonResponseModel> Results { get; } = people.ToList();

    /// <inheritdoc />
    public string? Token { get; } = token;
}