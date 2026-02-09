using Example.Api.Abstractions;
using Example.Api.Features.People.Models.Responses;

namespace Example.Api.Features.People.Services.Interfaces;

/// <summary>
/// Defines read-only operations for retrieving people responses.
/// </summary>
public interface IPeopleResponseService :
    IRetrieveById<Guid, PersonResponseModel>,
    IRetrieveById<string, PersonResponseModel>,
    IPage<PeoplePagingResponseModel, PersonResponseModel>,
    IScroll<PeopleScrollingResponseModel, PersonResponseModel>;