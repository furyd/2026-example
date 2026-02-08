using Example.Domain.Features.People.Repositories.Interfaces;
using FluentValidation;

namespace Example.Domain.Features.People.Services.Validators;

/// <summary>
/// Validates business rules for updating a person.
/// </summary>
public class UpdatePersonValidator : AbstractValidator<(Guid Id, IPerson Person)>
{
    private readonly IPeopleReadRepository _repository;

    /// <summary>
    /// Initializes validation rules for updating a person.
    /// </summary>
    /// <param name="repository">The repository used to check uniqueness constraints.</param>
    public UpdatePersonValidator(IPeopleReadRepository repository)
    {
        _repository = repository;

        RuleFor(model => model)
            .MustAsync(BeUniqueGovernmentId).WithMessage("Government Id must be unique or belong to the same person.");
    }

    /// <summary>
    /// Ensures the government identifier is unique or belongs to the target person.
    /// </summary>
    /// <param name="personWithId">The target person and identifier.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    private async Task<bool> BeUniqueGovernmentId(
        (Guid Id, IPerson Person) personWithId,
        CancellationToken cancellationToken)
    {
        var existingCandidate = await _repository.RetrieveById(
            personWithId.Person.GovernmentId,
            cancellationToken);

        return existingCandidate is null || existingCandidate.Id == personWithId.Id;
    }
}