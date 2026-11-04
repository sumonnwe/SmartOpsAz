using System;

namespace InventoryService.Infrastructure.Persistence.Entities;

/// <summary>
/// Represents an audit trail entry for inventory movements/changes.
/// Tracks all changes to inventory items with comprehensive audit information.
/// </summary>
public sealed class InventoryMovementEntity
{
    /// <summary>Unique identifier for this movement record.</summary>
    public Guid Id { get; set; }

    /// <summary>Foreign key to the inventory item.</summary>
    public Guid InventoryId { get; set; }

    /// <summary>Type of movement (e.g., Received, Transferred, Returned, Damaged, Lost).</summary>
    public int MovementType { get; set; }

    /// <summary>Department the item moved from.</summary>
    public string? FromDepartment { get; set; }

    /// <summary>Department the item moved to.</summary>
    public string? ToDepartment { get; set; }

    /// <summary>Location the item moved from.</summary>
    public string? FromLocation { get; set; }

    /// <summary>Location the item moved to.</summary>
    public string? ToLocation { get; set; }

    /// <summary>When the movement occurred.</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>User ID who initiated or recorded this movement (audit trail).</summary>
    public string? UserId { get; set; }

    /// <summary>When this record was created in the system.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>User ID who last modified this record.</summary>
    public string? ModifiedBy { get; set; }

    /// <summary>When this record was last modified.</summary>
    public DateTime? ModifiedAt { get; set; }

    /// <summary>Additional notes or comments about the movement.</summary>
    public string? Notes { get; set; }
}
