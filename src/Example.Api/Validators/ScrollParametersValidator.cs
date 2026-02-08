using Example.Api.Constants;
using Example.Api.Models;
using FluentValidation;
using Microsoft.AspNetCore.DataProtection;

namespace Example.Api.Validators;

/// <summary>
/// Validates scrolling parameters supplied by the API.
/// </summary>
public class ScrollParametersValidator : AbstractValidator<ScrollParameters>
{
    private readonly IDataProtector _protector;

    /// <summary>
    /// Initializes validation rules for scroll parameters.
    /// </summary>
    public ScrollParametersValidator(IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector(ProtectionPurposes.ScrollToken);

        RuleFor(model => model.PageSize).GreaterThan(0).WithMessage("Page size must be 1 or greater");
        RuleFor(model => model.Token).Must(IsProtectedTokenValid).WithMessage("Invalid scroll token");
    }

    /// <summary>
    /// Determines whether the provided value is a valid base64 token.
    /// </summary>
    /// <param name="value">The token value to validate.</param>
    /// <returns>True when the value is null or valid base64; otherwise false.</returns>
    private bool IsProtectedTokenValid(string? value)
    {
        if (value is null)
        {
            return true;
        }

        try
        {
            var unprotected = _protector.Unprotect(value);

            return int.TryParse(
                unprotected,
                out _);
        }
        catch
        {
            return false;
        }
    }
}