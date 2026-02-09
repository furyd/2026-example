using Example.Domain.Abstractions.Services.Interfaces;
using Example.Domain.Features.People.Repositories.Interfaces;

namespace Example.Domain.Features.People.Services.Interfaces;

/// <summary>
/// Provides domain-level operations for managing people.
/// </summary>
public interface IPeopleService : ICreate<IPerson>, IUpdate<IPerson>;