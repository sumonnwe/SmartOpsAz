using FluentValidation.TestHelper;
using IdentityService.Application.Authentication.Login;
using Xunit;

namespace IdentityService.Tests.Application;

public class LoginCommandValidatorTests
{
    private readonly LoginCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCredentials_Succeeds()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "validuser",
            Password = "validpassword"
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyUsername_Fails()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "",
            Password = "validpassword"
        };

        // Act & Assert
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Username);
    }

    [Fact]
    public void Validate_WithNullUsername_Fails()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = null!,
            Password = "validpassword"
        };

        // Act & Assert
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Username);
    }

    [Fact]
    public void Validate_WithWhitespaceUsername_Fails()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "   ",
            Password = "validpassword"
        };

        // Act & Assert
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Username);
    }

    [Fact]
    public void Validate_WithUsernameExceedsMaxLength_Fails()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = new string('a', 101), // Exceeds 100 character limit
            Password = "validpassword"
        };

        // Act & Assert
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Username);
    }

    [Fact]
    public void Validate_WithUsernameAtMaxLength_Succeeds()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = new string('a', 100), // Exactly 100 characters
            Password = "validpassword"
        };

        // Act & Assert
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveValidationErrorFor(x => x.Username);
    }

    [Fact]
    public void Validate_WithEmptyPassword_Fails()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "validuser",
            Password = ""
        };

        // Act & Assert
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Validate_WithNullPassword_Fails()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "validuser",
            Password = null!
        };

        // Act & Assert
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Validate_WithWhitespacePassword_Fails()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "validuser",
            Password = "   "
        };

        // Act & Assert
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Validate_WithPasswordExceedsMaxLength_Fails()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "validuser",
            Password = new string('a', 501) // Exceeds 500 character limit
        };

        // Act & Assert
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Validate_WithPasswordAtMaxLength_Succeeds()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "validuser",
            Password = new string('a', 500) // Exactly 500 characters
        };

        // Act & Assert
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Validate_WithBothCredentialsInvalid_FailsForBoth()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "",
            Password = ""
        };

        // Act & Assert
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Username);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }
}