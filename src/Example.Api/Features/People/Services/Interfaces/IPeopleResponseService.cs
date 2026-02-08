using Example.Api.Features.People.Models.Responses;
using OneOf;

namespace Example.Api.Features.People.Services.Interfaces;

/// <summary>
/// Defines read-only operations for retrieving people responses.
/// </summary>
public interface IPeopleResponseService
{
    /// <summary>
    /// Retrieves a person by their unique identifier.
    /// </summary>
    /// <param name="id">The person identifier.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    Task<PersonResponseModel?> RetrieveById(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a person by an alternative identifier.
    /// </summary>
    /// <param name="id">The alternative identifier.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    Task<PersonResponseModel?> RetrieveById(
        string id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a page of people with paging metadata.
    /// </summary>
    /// <param name="pageNumber">The page number to request.</param>
    /// <param name="pageSize">The number of items per page.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    Task<OneOf<PeoplePagingResponseModel, Exception>> Page(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a scrolling page of people with a continuation token.
    /// </summary>
    /// <param name="pageSize">The number of items per page.</param>
    /// <param name="token">The continuation token from the previous page.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    Task<OneOf<PeopleScrollingResponseModel, Exception>> Scroll(
        int pageSize,
        string? token = null,
        CancellationToken cancellationToken = default);
}