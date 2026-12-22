using Microsoft.EntityFrameworkCore;
using EnvironmentService.Domain.Entities;
using EnvironmentService.Infrastructure.Persistence.Entities;

namespace EnvironmentService.Infrastructure.Persistence;

/// <summary>
/// Entity Framework Core DbContext for the EnvironmentService.
/// </summary>
public sealed class EnvironmentDbContext : DbContext
{
    public DbSet<TemperatureSensorEntity> TemperatureSensors { get; set; } = null!;
    public DbSet<TemperatureReadingEntity> TemperatureReadings { get; set; } = null!;
    public DbSet<ExcursionHistoryEntity> ExcursionHistory { get; set; } = null!;

    public EnvironmentDbContext(DbContextOptions<EnvironmentDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EnvironmentDbContext).Assembly);

        // Global query filter removed: Soft-deleted sensors will be filtered in queries/services
        // This prevents query filter conflicts with required relationships to readings
    }
}