using CyberPortal.Api.DTOs.Auth;
using CyberPortal.Api.Validators;
using FluentAssertions;

namespace CyberPortal.Api.Tests.Validators;

public class RegisterRequestValidatorTests
{
    [Fact]
    public void Validate_Should_Fail_When_Password_Is_Weak()
    {
        var validator = new RegisterRequestValidator();
        var request = new RegisterRequest
        {
            Email = "user@example.com",
            Password = "weak"
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().NotBeEmpty();
    }

    [Fact]
    public void Validate_Should_Pass_With_Strong_Password()
    {
        var validator = new RegisterRequestValidator();
        var request = new RegisterRequest
        {
            Email = "user@example.com",
            Password = "StrongP@ssw0rd!"
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }
}
