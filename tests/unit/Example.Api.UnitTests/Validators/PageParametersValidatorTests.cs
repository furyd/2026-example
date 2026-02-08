using Example.Api.Models;
using Example.Api.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace Example.Api.UnitTests.Validators;

public class PageParametersValidatorTests
{
    [Fact]
    public void Validate_WhenPageSizeZero_ReturnsError()
    {
        var validator = new PageParametersValidator();
        var parameters = new PageParameters(PageNumber: 1, PageSize: 0);

        var result = validator.TestValidate(parameters);

        result.IsValid.Should().BeFalse();
        result.ShouldHaveValidationErrorFor(model => model.PageSize);
    }

    [Fact]
    public void Validate_WhenPageNumberZero_ReturnsError()
    {
        var validator = new PageParametersValidator();
        var parameters = new PageParameters(PageNumber: 0, PageSize: 10);

        var result = validator.TestValidate(parameters);

        result.IsValid.Should().BeFalse();
        result.ShouldHaveValidationErrorFor(model => model.PageNumber);
    }

    [Fact]
    public void Validate_WhenValid_ReturnsSuccess()
    {
        var validator = new PageParametersValidator();
        var parameters = new PageParameters(PageNumber: 2, PageSize: 25);

        var result = validator.TestValidate(parameters);

        result.IsValid.Should().BeTrue();
    }
}
