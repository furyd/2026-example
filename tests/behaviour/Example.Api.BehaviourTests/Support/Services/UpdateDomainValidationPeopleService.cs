using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Services.Interfaces;
using FluentValidation;
using OneOf;
using OneOf.Types;

namespace Example.Api.BehaviourTests.Support.Services;

/// <summary>
/// People service that succeeds on create and returns domain validation errors on update.
/// </summary>
internal sealed class UpdateDomainValidationPeopleService(IPeopleWriteRepository repository) : IPeopleService
{
    /// <inheritdoc />
    public async Task<OneOf<Guid?, Exception>> Create(IPerson person, CancellationToken cancellationToken)
    {
        var id = await repository.Create(person, cancellationToken);

        return id;
    }

    /// <inheritdoc />
    public Task<OneOf<None, Exception>> Update(Guid id, IPerson person, CancellationToken cancellationToken)
        => Task.FromResult<OneOf<None, Exception>>(new ValidationException("domain"));
}
