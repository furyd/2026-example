using Example.Api.Features.People.Models.Requests;
using FluentValidation;

namespace Example.Api.Features.People.Validators;

/// <summary>
/// Validates basic person request fields from the public API.
/// </summary>
public class PersonRequestValidator : AbstractValidator<PersonRequest>
{
    /// <summary>
    /// Initializes validation rules for a person request.
    /// </summary>
    public PersonRequestValidator()
    {
        RuleFor(model => model.GivenName).NotEmpty().WithMessage("Given name is required");
        RuleFor(model => model.FamilyName).NotEmpty().WithMessage("Family name is required");
        RuleFor(model => model.GovernmentId).NotEmpty().WithMessage("Government Id is required");
    }
}