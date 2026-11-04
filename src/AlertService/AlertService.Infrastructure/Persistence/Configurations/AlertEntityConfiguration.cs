using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlertService.Infrastructure.Persistence.Entities;

namespace AlertService.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity type configuration for AlertEntity.
/// </summary>
public sealed class AlertEntityConfiguration : IEntityTypeConfiguration<AlertEntity>
{
    public void Configure(EntityTypeBuilder<AlertEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.Message)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.SourceService)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.AcknowledgedByUserId)
            .HasMaxLength(256);

        builder.Property(x => x.ResolvedByUserId)
            .HasMaxLength(256);

        builder.Property(x => x.ResolutionNotes)
            .HasMaxLength(1000);

        // Unique constraint on SourceEventId for idempotency
        builder.HasIndex(x => x.SourceEventId)
            .IsUnique();

        // Indexes for querying
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.Severity);
        builder.HasIndex(x => x.CreatedAtUtc);
        builder.HasIndex(x => new { x.Status, x.CreatedAtUtc });

        // Foreign keys (optional, for related entities if they exist)
        builder.HasIndex(x => x.RelatedDeviceId);
        builder.HasIndex(x => x.RelatedSensorId);
        builder.HasIndex(x => x.RelatedAssetId);

        builder.ToTable("Alerts");
    }
}