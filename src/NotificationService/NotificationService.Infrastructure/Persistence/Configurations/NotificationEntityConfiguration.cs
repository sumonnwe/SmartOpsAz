using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotificationService.Infrastructure.Persistence.Entities;

namespace NotificationService.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity type configuration for NotificationEntity.
/// </summary>
public sealed class NotificationEntityConfiguration : IEntityTypeConfiguration<NotificationEntity>
{
    public void Configure(EntityTypeBuilder<NotificationEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.AlertTitle)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.Recipient)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.Subject)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.Body)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.FailureReason)
            .HasMaxLength(500);

        builder.Property(x => x.ExternalMessageId)
            .HasMaxLength(256);

        // Indexes for querying
        builder.HasIndex(x => x.AlertId);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.Channel);
        builder.HasIndex(x => x.CreatedAtUtc);
        builder.HasIndex(x => new { x.Status, x.CreatedAtUtc });
        builder.HasIndex(x => new { x.AlertId, x.Channel });

        builder.ToTable("Notifications");
    }
}