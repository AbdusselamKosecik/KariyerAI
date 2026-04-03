using FluentAssertions;
using KariyerAI.Application.Companies.Commands;

namespace KariyerAI.Tests.Application;

public class CreateCompanyCommandValidatorTests
{
    private readonly CreateCompanyCommandValidator _validator = new();

    [Fact]
    public void ValidInput_ShouldPassValidation()
    {
        var command = new CreateCompanyCommand("5421234567", "Test Firma", "Istanbul, Turkiye");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void EmptyPhone_ShouldFailValidation()
    {
        var command = new CreateCompanyCommand("", "Test Firma", "Istanbul, Turkiye");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "PhoneNumber");
    }

    [Fact]
    public void EmptyCompanyName_ShouldFailValidation()
    {
        var command = new CreateCompanyCommand("5421234567", "", "Istanbul, Turkiye");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "CompanyName");
    }

    [Fact]
    public void ShortCompanyName_ShouldFailValidation()
    {
        var command = new CreateCompanyCommand("5421234567", "A", "Istanbul, Turkiye");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "CompanyName");
    }

    [Fact]
    public void EmptyAddress_ShouldFailValidation()
    {
        var command = new CreateCompanyCommand("5421234567", "Test Firma", "");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Address");
    }

    [Fact]
    public void TooLongCompanyName_ShouldFailValidation()
    {
        var command = new CreateCompanyCommand("5421234567", new string('A', 201), "Istanbul, Turkiye");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "CompanyName");
    }
}
