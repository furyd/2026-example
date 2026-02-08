using Example.Api.Models;
using FluentValidation;

namespace Example.Api.Validators;

/// <summary>
/// Validates paging parameters supplied by the API.
/// </summary>
public class PageParametersValidator : AbstractValidator<PageParameters>
{
    /// <summary>
    /// Initializes validation rules for paging parameters.
    /// </summary>
    public PageParametersValidator()
    {
        RuleFor(model => model.PageSize).GreaterThan(0).WithMessage("Page size must be 1 or greater");
        RuleFor(model => model.PageNumber).GreaterThan(0).WithMessage("Page number must be 1 or greater");
    }
}