using Example.Api.Constants;
using Example.Api.Features.People.Models.Responses;
using Example.Api.Features.People.Services.Interfaces;
using Example.Api.Processors;
using Microsoft.AspNetCore.Mvc;

namespace Example.Api.Features.People.Controllers;

/// <summary>
/// Read actions for managing people.
/// </summary>
internal static class Queries
{
    /// <summary>
    /// Lists all people using scrolling.
    /// </summary>
    internal static async Task<IResult> Scroll(
        [FromServices] IPeopleResponseService service,
        [FromServices] ILoggerFactory loggerFactory,
        [FromQuery(Name = QueryStrings.PageSize)] int pageSize = 10,
        [FromHeader(Name = Headers.ScrollToken)] string? token = null,
        CancellationToken cancellationToken = default)
    {
        return await ResponseProcessor
            .Scroll<PeopleScrollingResponseModel, PersonResponseModel>(
                () => service.Scroll(
                    pageSize,
                    token,
                    cancellationToken),
                loggerFactory.CreateLogger(nameof(Queries)),
                cancellationToken);
    }

    /// <summary>
    /// Lists all people using paging.
    /// </summary>
    internal static async Task<IResult> Page(
        [FromServices] IPeopleResponseService service,
        [FromServices] ILoggerFactory loggerFactory,
        [FromQuery(Name = QueryStrings.PageNumber)] int pageNumber,
        [FromQuery(Name = QueryStrings.PageSize)] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        return await ResponseProcessor
            .Page<PeoplePagingResponseModel, PersonResponseModel>(
                () => service.Page(
                    pageNumber,
                    pageSize,
                    cancellationToken),
                loggerFactory.CreateLogger(nameof(Queries)),
                cancellationToken);
    }

    /// <summary>
    /// Gets a person by their unique identifier.
    /// </summary>
    internal static async Task<IResult> GetById(
        [FromServices] IPeopleResponseService service,
        [FromServices] ILoggerFactory loggerFactory,
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        return await ResponseProcessor
            .Query(
                service.RetrieveById(
                    id,
                    cancellationToken),
                loggerFactory.CreateLogger(nameof(Queries)),
                cancellationToken);
    }

    /// <summary>
    /// Gets a person by an alternative identifier.
    /// </summary>
    internal static async Task<IResult> GetByGovernmentId(
        [FromServices] IPeopleResponseService service,
        [FromServices] ILoggerFactory loggerFactory,
        [FromRoute] string governmentId,
        CancellationToken cancellationToken = default)
    {
        return await ResponseProcessor
            .Query(
                service.RetrieveById(
                    governmentId,
                    cancellationToken),
                loggerFactory.CreateLogger(nameof(Queries)),
                cancellationToken);
    }
}