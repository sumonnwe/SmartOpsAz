using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnvironmentService.Infrastructure.Persistence.Entities;

namespace EnvironmentService.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity type configuration for TemperatureSensorEntity.
/// </summary>
public sealed class TemperatureSensorEntityConfiguration : IEntityTypeConfiguration<TemperatureSensorEntity>
{
    public void Configure(EntityTypeBuilder<TemperatureSensorEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.SensorCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.SensorName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.Location)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.MinimumThreshold)
            .HasPrecision(5, 2);

        builder.Property(x => x.MaximumThreshold)
            .HasPrecision(5, 2);

        builder.Property(x => x.CurrentTemperature)
            .HasPrecision(5, 2);

        builder.Property(x => x.LastAlertTemperature)
            .HasPrecision(5, 2);

        // Unique constraint on SensorCode
        builder.HasIndex(x => x.SensorCode)
            .IsUnique()
            .HasFilter("NOT \"IsDeleted\"");

        // Index for querying active sensors
        builder.HasIndex(x => x.Status)
            .HasFilter("NOT \"IsDeleted\"");

        // Navigation
        builder.HasMany(x => x.Readings)
            .WithOne(x => x.Sensor)
            .HasForeignKey(x => x.SensorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("TemperatureSensors");
    }
}   