using Example.Api.Features.People.Models.Responses;
using Example.Domain.Abstractions.Services.Interfaces;

namespace Example.Api.Features.People.Services.Interfaces;

/// <summary>
/// Defines read-only operations for retrieving people responses.
/// </summary>
public interface IPeopleResponseService :
    IRetrieveById<Guid, PersonResponseModel>,
    IRetrieveById<string, PersonResponseModel>,
    IPage<PeoplePagingResponseModel>,
    IScroll<PeopleScrollingResponseModel>;