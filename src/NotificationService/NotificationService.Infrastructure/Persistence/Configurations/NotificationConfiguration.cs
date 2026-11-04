using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotificationService.Infrastructure.Persistence.Entities;

namespace NotificationService.Infrastructure.Persistence.Configurations;

public sealed class NotificationConfiguration : IEntityTypeConfiguration<NotificationEntity>
{
    public void Configure(EntityTypeBuilder<NotificationEntity> builder)
    {
        builder.ToTable("Notifications");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Id)
            .ValueGeneratedNever();

        builder.Property(n => n.Recipient)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(n => n.Subject)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(n => n.Body)
            .IsRequired();

        builder.Property(n => n.Channel)
            .IsRequired();

        builder.Property(n => n.Priority)
            .IsRequired();

        builder.Property(n => n.Status)
            .IsRequired();

        builder.Property(n => n.RelatedEventId)
            .HasMaxLength(100);

        builder.Property(n => n.FailureReason)
            .HasMaxLength(1000);

        builder.Property(n => n.CreatedAtUtc)
            .IsRequired();

        builder.Property(n => n.UpdatedAtUtc)
            .IsRequired();

        builder.Property(n => n.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasIndex(n => n.Status);
        builder.HasIndex(n => n.Channel);
        builder.HasIndex(n => n.CreatedAtUtc);
        builder.HasIndex(n => n.IsDeleted);
    }
}
