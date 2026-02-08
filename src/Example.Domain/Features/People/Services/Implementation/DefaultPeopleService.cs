using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Services.Interfaces;
using Example.Domain.Features.People.Services.Validators;
using FluentValidation;
using OneOf;
using OneOf.Types;

namespace Example.Domain.Features.People.Services.Implementation;

/// <summary>
/// Default domain implementation for managing people.
/// </summary>
/// <param name="repository">Repository used for write operations.</param>
/// <param name="createValidator">Validator for create operations.</param>
/// <param name="updateValidator">Validator for update operations.</param>
public class DefaultPeopleService(
    IPeopleWriteRepository repository,
    CreatePersonValidator createValidator,
    UpdatePersonValidator updateValidator) : IPeopleService
{
    /// <inheritdoc />
    public async Task<OneOf<Guid?, Exception>> Create(
        IPerson person,
        CancellationToken cancellationToken)
    {
        var validationResult = await createValidator.ValidateAsync(
            person,
            cancellationToken);

        if (validationResult.IsValid)
        {
            return await repository.Create(
                person,
                cancellationToken);
        }

        return new ValidationException(validationResult.Errors);
    }

    /// <inheritdoc />
    public async Task<OneOf<None, Exception>> Update(
        Guid id,
        IPerson person,
        CancellationToken cancellationToken)
    {
        var validationResult = await updateValidator.ValidateAsync(
            (id, person),
            cancellationToken);

        if (!validationResult.IsValid)
        {
            return new ValidationException(validationResult.Errors);
        }

        await repository.Update(
            id,
            person,
            cancellationToken);
        return new None();
    }
}