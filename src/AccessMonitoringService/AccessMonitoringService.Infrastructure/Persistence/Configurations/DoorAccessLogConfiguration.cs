using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AccessMonitoringService.Infrastructure.Persistence.Entities;

namespace AccessMonitoringService.Infrastructure.Persistence.Configurations;

public sealed class DoorAccessLogConfiguration : IEntityTypeConfiguration<DoorAccessLogEntity>
{
    public void Configure(EntityTypeBuilder<DoorAccessLogEntity> builder)
    {
        builder.ToTable("DoorAccessLogs");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .ValueGeneratedNever();

        builder.Property(d => d.DoorId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.DoorName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(d => d.CardId)
            .HasMaxLength(100);

        builder.Property(d => d.UserId)
            .HasMaxLength(100);

        builder.Property(d => d.PersonName)
            .HasMaxLength(255);

        builder.Property(d => d.AccessType)
            .IsRequired();

        builder.Property(d => d.AccessTime)
            .IsRequired();

        builder.Property(d => d.Location)
            .HasMaxLength(255);

        builder.Property(d => d.Notes)
            .HasMaxLength(500);

        builder.Property(d => d.CreatedAt)
            .IsRequired();

        builder.Property(d => d.UpdatedAt)
            .IsRequired();

        builder.Property(d => d.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasIndex(d => d.DoorId);
        builder.HasIndex(d => d.AccessTime);
        builder.HasIndex(d => d.AccessType);
        builder.HasIndex(d => d.IsAlertGenerated);
        builder.HasIndex(d => d.IsDeleted);
    }
}
