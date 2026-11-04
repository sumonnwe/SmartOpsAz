using Microsoft.EntityFrameworkCore;
using NotificationService.Domain.Entities;
using NotificationService.Infrastructure.Persistence.Entities;

namespace NotificationService.Infrastructure.Persistence;

/// <summary>
/// Entity Framework Core DbContext for NotificationService.
/// </summary>
public sealed class NotificationDbContext : DbContext
{
    public DbSet<NotificationEntity> Notifications { get; set; } = null!;

    public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NotificationDbContext).Assembly);
    }
}
