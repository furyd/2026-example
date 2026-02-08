using Example.Api.Features.People.Models.Requests;
using Example.Api.Features.People.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace Example.Api.UnitTests.Features.People.Validators;

public class PersonRequestValidatorTests
{
    [Fact]
    public void Validate_WhenMissingFields_ReturnsErrors()
    {
        var validator = new PersonRequestValidator();
        var person = new PersonRequest();

        var result = validator.TestValidate(person);

        result.IsValid.Should().BeFalse();
        result.ShouldHaveValidationErrorFor(model => model.GivenName);
        result.ShouldHaveValidationErrorFor(model => model.FamilyName);
        result.ShouldHaveValidationErrorFor(model => model.GovernmentId);
    }

    [Fact]
    public void Validate_WhenValid_ReturnsSuccess()
    {
        var validator = new PersonRequestValidator();
        var person = new PersonRequest
        {
            GivenName = "Ada",
            FamilyName = "Lovelace",
            GovernmentId = "123-45-6789"
        };

        var result = validator.TestValidate(person);

        result.IsValid.Should().BeTrue();
    }
}
