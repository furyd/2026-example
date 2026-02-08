using Example.Domain.Features.People.Repositories.Interfaces;
using FluentValidation;

namespace Example.Domain.Features.People.Services.Validators;

/// <summary>
/// Validates business rules for creating a person.
/// </summary>
public class CreatePersonValidator : AbstractValidator<IPerson>
{
    private readonly IPeopleReadRepository _repository;

    /// <summary>
    /// Initializes validation rules for creating a person.
    /// </summary>
    /// <param name="repository">The repository used to check uniqueness constraints.</param>
    public CreatePersonValidator(IPeopleReadRepository repository)
    {
        _repository = repository;

        RuleFor(model => model.GovernmentId)
            .MustAsync(BeUniqueGovernmentId).WithMessage("Government Id must be unique.");
    }

    /// <summary>
    /// Ensures the government identifier is not already used.
    /// </summary>
    /// <param name="governmentId">The government identifier to check.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    private async Task<bool> BeUniqueGovernmentId(
        string governmentId,
        CancellationToken cancellationToken)
    {
        var existingCandidate = await _repository.RetrieveById(
            governmentId,
            cancellationToken);
        return existingCandidate is null;
    }
}