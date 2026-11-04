using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InventoryService.Infrastructure.Persistence.Entities;

namespace InventoryService.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuration for the InventoryMovementEntity using EF Core Fluent API.
/// Defines table structure, indexes, and constraints for the inventory_movements table.
/// </summary>
public sealed class InventoryMovementConfiguration : IEntityTypeConfiguration<InventoryMovementEntity>
{
    public void Configure(EntityTypeBuilder<InventoryMovementEntity> builder)
    {
        builder.ToTable("inventory_movements");

        // Primary key
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasDefaultValueSql("gen_random_uuid()");

        // Foreign key and required fields
        builder.Property(x => x.InventoryId)
            .HasColumnName("inventory_id")
            .IsRequired();

        builder.Property(x => x.MovementType)
            .HasColumnName("movement_type")
            .IsRequired();

        // Movement details
        builder.Property(x => x.FromDepartment)
            .HasColumnName("from_department")
            .HasMaxLength(100);

        builder.Property(x => x.ToDepartment)
            .HasColumnName("to_department")
            .HasMaxLength(100);

        builder.Property(x => x.FromLocation)
            .HasColumnName("from_location")
            .HasMaxLength(200);

        builder.Property(x => x.ToLocation)
            .HasColumnName("to_location")
            .HasMaxLength(200);

        builder.Property(x => x.OccurredAt)
            .HasColumnName("occurred_at")
            .IsRequired();

        // Audit trail fields
        builder.Property(x => x.UserId)
            .HasColumnName("user_id")
            .HasMaxLength(100);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("now() at time zone 'utc'");

        builder.Property(x => x.ModifiedBy)
            .HasColumnName("modified_by")
            .HasMaxLength(100);

        builder.Property(x => x.ModifiedAt)
            .HasColumnName("modified_at");

        // Notes field for additional context
        builder.Property(x => x.Notes)
            .HasColumnName("notes")
            .HasMaxLength(1000);

        // Indexes for query performance
        // Index on inventory_id for fast lookups of all movements for an item
        builder.HasIndex(x => x.InventoryId)
            .HasDatabaseName("ix_inventory_movements_inventory_id");

        // Composite index on inventory_id + occurred_at for efficient range queries
        builder.HasIndex(x => new { x.InventoryId, x.OccurredAt })
            .HasDatabaseName("ix_inventory_movements_inventory_occurred");

        // Index on user_id for audit tracking queries
        builder.HasIndex(x => x.UserId)
            .HasDatabaseName("ix_inventory_movements_user_id");

        // Index on created_at for temporal queries
        builder.HasIndex(x => x.CreatedAt)
            .HasDatabaseName("ix_inventory_movements_created_at");

        // Composite index for asset code + serial number uniqueness (via inventory_id relationship)
        // Note: This will be enforced through the InventoryItemEntity configuration
    }
}
