using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnvironmentService.Infrastructure.Persistence.Entities;

namespace EnvironmentService.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity type configuration for TemperatureReadingEntity.
/// </summary>
public sealed class TemperatureReadingEntityConfiguration : IEntityTypeConfiguration<TemperatureReadingEntity>
{
    public void Configure(EntityTypeBuilder<TemperatureReadingEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Temperature)
            .HasPrecision(5, 2);

        // Index for efficient range queries
        builder.HasIndex(x => new { x.SensorId, x.ReadingAtUtc })
            .IsUnique();

        // Index for cleanup of old readings
        builder.HasIndex(x => x.RecordedAtUtc);

        builder.ToTable("TemperatureReadings");
    }
}