using Example.Domain.Abstractions.Repositories.Interfaces;

namespace Example.Domain.Features.People.Repositories.Interfaces;

/// <summary>
/// Repository interface for creating, updating, and deleting people.
/// </summary>
public interface IPeopleWriteRepository :
    ICreate<Guid?, IPerson>,
    IUpdate<Guid, IPerson>,
    IDelete<Guid>;