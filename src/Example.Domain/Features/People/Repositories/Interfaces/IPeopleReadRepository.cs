using Example.Domain.Abstractions.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Models;

namespace Example.Domain.Features.People.Repositories.Interfaces;

/// <summary>
/// Repository interface for managing candidate entities with full CRUD operations.
/// </summary>
public interface IPeopleReadRepository :
    IScroll<Person>,
    IPage<PagingPeople>,
    IRetrieveById<Guid, Person>,
    IRetrieveById<string, Person>;