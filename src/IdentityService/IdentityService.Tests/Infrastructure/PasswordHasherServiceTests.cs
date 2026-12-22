using IdentityService.Infrastructure.Authentication;
using Xunit;

namespace IdentityService.Tests.Infrastructure;

public class PasswordHasherServiceTests
{
    private readonly PasswordHasherService _passwordHasher = new();

    [Fact]
    public void HashPassword_WithValidPassword_ReturnsHashedPassword()
    {
        // Arrange
        var password = "MySecurePassword123!";

        // Act
        var hash = _passwordHasher.HashPassword(password);

        // Assert
        Assert.NotNull(hash);
        Assert.NotEmpty(hash);
        Assert.NotEqual(password, hash); // Hash should not equal plaintext
    }

    [Fact]
    public void HashPassword_WithSamePassword_ProducesDifferentHashes()
    {
        // Arrange
        var password = "SamePassword456!";

        // Act
        var hash1 = _passwordHasher.HashPassword(password);
        var hash2 = _passwordHasher.HashPassword(password);

        // Assert
        Assert.NotEqual(hash1, hash2); // Different salts produce different hashes
    }

    [Fact]
    public void VerifyPassword_WithCorrectPassword_ReturnsTrue()
    {
        // Arrange
        var password = "CorrectPassword789!";
        var hash = _passwordHasher.HashPassword(password);

        // Act
        var result = _passwordHasher.VerifyPassword(password, hash);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_WithIncorrectPassword_ReturnsFalse()
    {
        // Arrange
        var correctPassword = "CorrectPassword123!";
        var wrongPassword = "WrongPassword456!";
        var hash = _passwordHasher.HashPassword(correctPassword);

        // Act
        var result = _passwordHasher.VerifyPassword(wrongPassword, hash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void VerifyPassword_WithEmptyPassword_ReturnsFalse()
    {
        // Arrange
        var password = "ValidPassword123!";
        var hash = _passwordHasher.HashPassword(password);

        // Act
        var result = _passwordHasher.VerifyPassword("", hash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void VerifyPassword_WithNullOrInvalidHash_ReturnsFalse()
    {
        // Arrange
        var password = "ValidPassword123!";
        var invalidHash = "InvalidHashFormat";

        // Act
        var result = _passwordHasher.VerifyPassword(password, invalidHash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void HashPassword_AndVerify_WorksTogether()
    {
        // Arrange
        var password = "IntegrationTestPassword789!";

        // Act
        var hash = _passwordHasher.HashPassword(password);
        var verifyResult = _passwordHasher.VerifyPassword(password, hash);

        // Assert
        Assert.True(verifyResult);
    }
}