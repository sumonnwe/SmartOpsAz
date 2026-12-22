using System;
using System.Threading;
using System.Threading.Tasks;
using IdentityService.Application.Abstractions;
using IdentityService.Domain.Entities;
using IdentityService.Domain.Enums;
using IdentityService.Infrastructure.Persistence;
using IdentityService.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;
using Xunit;

namespace IdentityService.Tests.Infrastructure;

public class UserRepositoryTests
{
    private IdentityDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<IdentityDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new IdentityDbContext(options);
    }

    [Fact]
    public async Task AddAsync_WithValidUser_PersistsUserToDatabase()
    {
        // Arrange
        using var dbContext = CreateDbContext();
        var repository = new UserRepository(dbContext);
        var user = User.Create("newuser", "hashedpassword", UserRole.Nurse);

        // Act
        await repository.AddAsync(user, CancellationToken.None);

        // Assert
        var retrievedUser = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
        Assert.NotNull(retrievedUser);
        Assert.Equal(user.Username, retrievedUser.Username);
        Assert.Equal(user.Role, retrievedUser.Role);
    }

    [Fact]
    public async Task GetByUsernameAsync_WithExistingUser_ReturnsUser()
    {
        // Arrange
        using var dbContext = CreateDbContext();
        var repository = new UserRepository(dbContext);
        var user = User.Create("existinguser", "hash", UserRole.Admin);
        await repository.AddAsync(user, CancellationToken.None);

        // Act
        var retrievedUser = await repository.GetByUsernameAsync("EXISTINGUSER", CancellationToken.None);

        // Assert
        Assert.NotNull(retrievedUser);
        Assert.Equal(user.Id, retrievedUser.Id);
        Assert.Equal("existinguser", retrievedUser.Username);
        Assert.Equal("EXISTINGUSER", retrievedUser.NormalizedUsername);
    }

    [Fact]
    public async Task GetByUsernameAsync_WithNonExistentUser_ReturnsNull()
    {
        // Arrange
        using var dbContext = CreateDbContext();
        var repository = new UserRepository(dbContext);

        // Act
        var retrievedUser = await repository.GetByUsernameAsync("NONEXISTENT", CancellationToken.None);

        // Assert
        Assert.Null(retrievedUser);
    }

    [Fact]
    public async Task GetByUsernameAsync_IsCaseInsensitive()
    {
        // Arrange
        using var dbContext = CreateDbContext();
        var repository = new UserRepository(dbContext);
        var user = User.Create("CaseSensitiveTest", "hash", UserRole.Nurse);
        await repository.AddAsync(user, CancellationToken.None);

        // Act
        var result1 = await repository.GetByUsernameAsync("CASESENSITIVETEST", CancellationToken.None);
        var result2 = await repository.GetByUsernameAsync("casesensitivetest", CancellationToken.None);
        var result3 = await repository.GetByUsernameAsync("CaseSensitiveTest", CancellationToken.None);

        // Assert
        Assert.NotNull(result1);
        Assert.NotNull(result2);
        Assert.NotNull(result3);
        Assert.Equal(result1.Id, result2.Id);
        Assert.Equal(result2.Id, result3.Id);
    }

    [Fact]
    public async Task AddAsync_MultipleUsers_AllArePersistedAndRetrievable()
    {
        // Arrange
        using var dbContext = CreateDbContext();
        var repository = new UserRepository(dbContext);
        var user1 = User.Create("user1", "hash1", UserRole.Admin);
        var user2 = User.Create("user2", "hash2", UserRole.Nurse);
        var user3 = User.Create("user3", "hash3", UserRole.BiomedicalEngineer);

        // Act
        await repository.AddAsync(user1, CancellationToken.None);
        await repository.AddAsync(user2, CancellationToken.None);
        await repository.AddAsync(user3, CancellationToken.None);

        // Assert
        var result1 = await repository.GetByUsernameAsync("USER1", CancellationToken.None);
        var result2 = await repository.GetByUsernameAsync("USER2", CancellationToken.None);
        var result3 = await repository.GetByUsernameAsync("USER3", CancellationToken.None);

        Assert.NotNull(result1);
        Assert.NotNull(result2);
        Assert.NotNull(result3);
        Assert.Equal("user1", result1.Username);
        Assert.Equal("user2", result2.Username);
        Assert.Equal("user3", result3.Username);
    }

    [Fact]
    public async Task GetByUsernameAsync_ReturnsAsNoTracking()
    {
        // Arrange
        using var dbContext = CreateDbContext();
        var repository = new UserRepository(dbContext);
        var user = User.Create("trackingtest", "hash", UserRole.SecurityOfficer);
        await repository.AddAsync(user, CancellationToken.None);

        // Act
        var retrievedUser = await repository.GetByUsernameAsync("TRACKINGTEST", CancellationToken.None);

        // Assert
        Assert.NotNull(retrievedUser);
        Assert.Equal(EntityState.Detached, dbContext.Entry(retrievedUser).State);
    }
}