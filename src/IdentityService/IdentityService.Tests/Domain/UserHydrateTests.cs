using System;
using IdentityService.Domain.Entities;
using IdentityService.Domain.Enums;
using Xunit;

namespace IdentityService.Tests.Domain;

public class UserHydrateTests
{
    [Fact]
    public void Hydrate_WithValidData_CreatesUserWithAllPropertiesSet()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var username = "hydrateduser";
        var normalizedUsername = "HYDRATEDUSER";
        var passwordHash = "hashedpassword";
        var role = UserRole.BiomedicalEngineer;
        var isActive = true;
        var createdAt = DateTime.UtcNow.AddDays(-10);

        // Act
        var user = User.Hydrate(userId, username, normalizedUsername, passwordHash, role, isActive, createdAt);

        // Assert
        Assert.Equal(userId, user.Id);
        Assert.Equal(username, user.Username);
        Assert.Equal(normalizedUsername, user.NormalizedUsername);
        Assert.Equal(passwordHash, user.PasswordHash);
        Assert.Equal(role, user.Role);
        Assert.Equal(isActive, user.IsActive);
        Assert.Equal(createdAt, user.CreatedAt);
    }

    [Fact]
    public void Hydrate_WithInactiveUser_CreatesInactiveUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var username = "inactiveuser";

        // Act
        var user = User.Hydrate(userId, username, "INACTIVEUSER", "hash", UserRole.Nurse, false, DateTime.UtcNow);

        // Assert
        Assert.False(user.IsActive);
    }

    [Fact]
    public void Hydrate_WithDifferentRoles_CreatesUsersWithCorrectRoles()
    {
        // Arrange
        var userId1 = Guid.NewGuid();
        var userId2 = Guid.NewGuid();
        var userId3 = Guid.NewGuid();

        // Act
        var adminUser = User.Hydrate(userId1, "admin", "ADMIN", "hash", UserRole.Admin, true, DateTime.UtcNow);
        var engineerUser = User.Hydrate(userId2, "engineer", "ENGINEER", "hash", UserRole.BiomedicalEngineer, true, DateTime.UtcNow);
        var nurseUser = User.Hydrate(userId3, "nurse", "NURSE", "hash", UserRole.Nurse, true, DateTime.UtcNow);

        // Assert
        Assert.Equal(UserRole.Admin, adminUser.Role);
        Assert.Equal(UserRole.BiomedicalEngineer, engineerUser.Role);
        Assert.Equal(UserRole.Nurse, nurseUser.Role);
    }

    [Fact]
    public void Hydrate_PreservesHistoricalCreatedAtDate()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var historicalDate = new DateTime(2020, 01, 01, 12, 0, 0, DateTimeKind.Utc);

        // Act
        var user = User.Hydrate(userId, "olduser", "OLDUSER", "hash", UserRole.Admin, true, historicalDate);

        // Assert
        Assert.Equal(historicalDate, user.CreatedAt);
    }

    [Fact]
    public void Hydrate_AndDeactivate_WorksTogether()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var user = User.Hydrate(userId, "testuser", "TESTUSER", "hash", UserRole.SecurityOfficer, true, DateTime.UtcNow);
        user.Deactivate();

        // Assert
        Assert.False(user.IsActive);
    }
}