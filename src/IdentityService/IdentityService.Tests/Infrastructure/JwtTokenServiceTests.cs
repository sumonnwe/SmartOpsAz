using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using IdentityService.Domain.Entities;
using IdentityService.Domain.Enums;
using IdentityService.Infrastructure.Authentication;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace IdentityService.Tests.Infrastructure;

public class JwtTokenServiceTests
{
    private readonly JwtTokenService _jwtTokenService;
    private readonly JwtOptions _validOptions;

    public JwtTokenServiceTests()
    {
        _validOptions = new JwtOptions
        {
            Issuer = "SmartOpsIdentityService",
            Audience = "SmartOpsClients",
            SigningKey = "ThisIsAVeryLongSecureSigningKeyForTestingPurposesOnlyAtLeast256BitsLongForHmacSha256Algorithm",
            ExpirationMinutes = 60
        };

        var options = Options.Create(_validOptions);
        var logger = NullLogger<JwtTokenService>.Instance;
        _jwtTokenService = new JwtTokenService(options, logger);
    }

    [Fact]
    public void GenerateToken_WithValidUser_ReturnsValidJwt()
    {
        // Arrange
        var user = User.Create("testuser", "hashedpassword", UserRole.BiomedicalEngineer);

        // Act
        var token = _jwtTokenService.GenerateToken(user);

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);
        Assert.Contains(".", token); // JWT format: header.payload.signature
    }

    [Fact]
    public void GenerateToken_WithValidUser_TokenCanBeRead()
    {
        // Arrange
        var user = User.Create("testuser", "hashedpassword", UserRole.Admin);

        // Act
        var token = _jwtTokenService.GenerateToken(user);

        // Assert
        var handler = new JwtSecurityTokenHandler();
        Assert.True(handler.CanReadToken(token));
    }

    [Fact]
    public void GenerateToken_WithValidUser_ContainsExpectedClaims()
    {
        // Arrange
        var user = User.Create("alice@example.com", "hash", UserRole.Nurse);

        // Act
        var token = _jwtTokenService.GenerateToken(user);

        // Assert
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        Assert.NotNull(jwtToken.Claims);
        Assert.Contains(jwtToken.Claims, c => c.Type == "sub" && c.Value == user.Id.ToString());
        Assert.Contains(jwtToken.Claims, c => c.Type == "unique_name" && c.Value == user.Username);
        Assert.Contains(jwtToken.Claims, c => c.Type == "role" && c.Value == user.Role.ToString());
        Assert.Single(jwtToken.Claims.Where(c => c.Type == "jti")); // JWT ID (unique)
    }

    [Fact]
    public void GenerateToken_WithValidUser_HasCorrectIssuerAndAudience()
    {
        // Arrange
        var user = User.Create("bob", "hash", UserRole.SecurityOfficer);

        // Act
        var token = _jwtTokenService.GenerateToken(user);

        // Assert
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        Assert.Equal(_validOptions.Issuer, jwtToken.Issuer);
        Assert.Single(jwtToken.Audiences);
        Assert.Equal(_validOptions.Audience, jwtToken.Audiences.First());
    }

    [Fact]
    public void GenerateToken_WithValidUser_ExpirationIsCorrect()
    {
        // Arrange
        var user = User.Create("charlie", "hash", UserRole.MaintenanceEngineer);
        var beforeGeneration = DateTime.UtcNow;

        // Act
        var token = _jwtTokenService.GenerateToken(user);

        // Assert
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        Assert.NotNull(jwtToken.ValidTo);
        var expectedExpiration = beforeGeneration.AddMinutes(_validOptions.ExpirationMinutes);
        // Allow 5 second tolerance for execution time
        Assert.InRange(jwtToken.ValidTo, expectedExpiration.AddSeconds(-5), expectedExpiration.AddSeconds(5));
    }

    [Fact]
    public void GenerateToken_DifferentUsers_ProduceDifferentTokens()
    {
        // Arrange
        var user1 = User.Create("user1", "hash1", UserRole.Admin);
        var user2 = User.Create("user2", "hash2", UserRole.Nurse);

        // Act
        var token1 = _jwtTokenService.GenerateToken(user1);
        var token2 = _jwtTokenService.GenerateToken(user2);

        // Assert
        Assert.NotEqual(token1, token2);
    }
}