using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlertService.Infrastructure.Persistence.Entities;

namespace AlertService.Infrastructure.Persistence.Configurations;

/// <summary>
/// Entity Framework Core configuration for AlertRuleEntity.
/// </summary>
public class AlertRuleEntityConfiguration : IEntityTypeConfiguration<AlertRuleEntity>
{
    public void Configure(EntityTypeBuilder<AlertRuleEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasMaxLength(36)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(1024);

        builder.Property(x => x.EventType)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(x => x.Condition)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(x => x.Severity)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.IsEnabled)
            .HasDefaultValue(true);

        builder.Property(x => x.NotificationChannelsJson)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("NOW()")
            .IsRequired();

        builder.Property(x => x.UpdatedAt);

        // Create index for EventType queries
        builder.HasIndex(x => x.EventType);

        // Create index for IsEnabled queries
        builder.HasIndex(x => x.IsEnabled);

        builder.ToTable("AlertRules");
    }
}
