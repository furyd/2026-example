using Example.Api.Models;
using Example.Api.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;
using Microsoft.AspNetCore.DataProtection;

namespace Example.Api.UnitTests.Validators;

public class ScrollParametersValidatorTests
{
    private const string ScrollTokenPurpose = "scroll-token";

    [Fact]
    public void Validate_WhenPageSizeZero_ReturnsError()
    {
        var validator = CreateValidator();
        var parameters = new ScrollParameters(PageSize: 0, Token: null);

        var result = validator.TestValidate(parameters);

        result.IsValid.Should().BeFalse();
        result.ShouldHaveValidationErrorFor(model => model.PageSize);
    }

    [Fact]
    public void Validate_WhenTokenInvalid_ReturnsError()
    {
        var validator = CreateValidator();
        var parameters = new ScrollParameters(PageSize: 10, Token: "invalid-token");

        var result = validator.TestValidate(parameters);

        result.IsValid.Should().BeFalse();
        result.ShouldHaveValidationErrorFor(model => model.Token);
    }

    [Fact]
    public void Validate_WhenTokenNull_ReturnsSuccess()
    {
        var validator = CreateValidator();
        var parameters = new ScrollParameters(PageSize: 10, Token: null);

        var result = validator.TestValidate(parameters);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WhenTokenValid_ReturnsSuccess()
    {
        var provider = DataProtectionProvider.Create("Example.Api.UnitTests");
        var protector = provider.CreateProtector(ScrollTokenPurpose);
        var token = protector.Protect("42");
        var validator = new ScrollParametersValidator(provider);
        var parameters = new ScrollParameters(PageSize: 10, Token: token);

        var result = validator.TestValidate(parameters);

        result.IsValid.Should().BeTrue();
    }

    private static ScrollParametersValidator CreateValidator()
    {
        var provider = DataProtectionProvider.Create("Example.Api.UnitTests");
        return new ScrollParametersValidator(provider);
    }
}
