using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnvironmentService.Infrastructure.Persistence.Entities;

namespace EnvironmentService.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity type configuration for ExcursionHistoryEntity.
/// </summary>
public sealed class ExcursionHistoryEntityConfiguration : IEntityTypeConfiguration<ExcursionHistoryEntity>
{
    public void Configure(EntityTypeBuilder<ExcursionHistoryEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasMaxLength(50);

        builder.Property(x => x.ZoneId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Temperature)
            .HasPrecision(5, 2);

        builder.Property(x => x.MinThreshold)
            .HasPrecision(5, 2);

        builder.Property(x => x.MaxThreshold)
            .HasPrecision(5, 2);

        // Indexes for efficient querying
        builder.HasIndex(x => new { x.ZoneId, x.OccurredAt })
            .HasDatabaseName("IX_ExcursionHistory_ZoneId_OccurredAt");

        builder.HasIndex(x => x.CreatedAtUtc)
            .HasDatabaseName("IX_ExcursionHistory_CreatedAtUtc");

        builder.ToTable("ExcursionHistory");
    }
}
