using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InventoryService.Infrastructure.Persistence.Entities;

namespace InventoryService.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuration for the InventoryItemEntity using EF Core Fluent API.
/// Defines table structure, indexes, constraints, and uniqueness rules.
/// </summary>
internal sealed class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItemEntity>
{
    public void Configure(EntityTypeBuilder<InventoryItemEntity> builder)
    {
        builder.ToTable("inventory_items");

        // Primary key
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .IsRequired()
            .HasDefaultValueSql("gen_random_uuid()");

        // Core properties
        builder.Property(x => x.AssetTag)
            .HasColumnName("asset_tag")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.SerialNumber)
            .HasColumnName("serial_number")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.DeviceName)
            .HasColumnName("device_name")
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.DeviceType)
            .HasColumnName("device_type")
            .HasMaxLength(100);

        builder.Property(x => x.Department)
            .HasColumnName("department")
            .HasMaxLength(100);

        builder.Property(x => x.Location)
            .HasColumnName("location")
            .HasMaxLength(200);

        // Status and soft delete
        builder.Property(x => x.Status)
            .HasColumnName("status")
            .IsRequired();

        builder.Property(x => x.IsDeleted)
            .HasColumnName("is_deleted")
            .IsRequired()
            .HasDefaultValue(false);

        // Audit timestamps
        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("now() at time zone 'utc'");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired()
            .HasDefaultValueSql("now() at time zone 'utc'");

        // Unique indexes for asset identification
        // AssetTag must be globally unique
        builder.HasIndex(x => x.AssetTag)
            .IsUnique()
            .HasDatabaseName("ux_inventory_asset_tag");

        // SerialNumber must be globally unique
        builder.HasIndex(x => x.SerialNumber)
            .IsUnique()
            .HasDatabaseName("ux_inventory_serial_number");

        // Composite unique index on AssetTag + SerialNumber for additional integrity
        // This ensures that the combination is also unique across the database
        builder.HasIndex(x => new { x.AssetTag, x.SerialNumber })
            .IsUnique()
            .HasDatabaseName("ux_inventory_asset_tag_serial_number");

        // Performance indexes
        // Index on status for filtering active items
        builder.HasIndex(x => x.Status)
            .HasDatabaseName("ix_inventory_status");

        // Index on department for departmental queries
        builder.HasIndex(x => x.Department)
            .HasDatabaseName("ix_inventory_department");

        // Index on location for location-based queries
        builder.HasIndex(x => x.Location)
            .HasDatabaseName("ix_inventory_location");

        // Composite index for common search patterns
        builder.HasIndex(x => new { x.Department, x.Status })
            .HasDatabaseName("ix_inventory_department_status");

        // Composite index for device type and status
        builder.HasIndex(x => new { x.DeviceType, x.Status })
            .HasDatabaseName("ix_inventory_device_type_status");
    }
}
