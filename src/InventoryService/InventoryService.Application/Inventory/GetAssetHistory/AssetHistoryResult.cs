using System;
using System.Collections.Generic;

namespace InventoryService.Application.Inventory.GetAssetHistory;

/// <summary>
/// Complete audit trail result for an asset's movement history.
/// Contains all movements and related audit information for a specific inventory item.
/// </summary>
public sealed class AssetHistoryResult
{
    /// <summary>The ID of the inventory item.</summary>
    public Guid InventoryId { get; set; }

    /// <summary>The list of all movements/audit entries for this asset.</summary>
    public List<AssetHistoryEntry> Movements { get; set; } = new();

    /// <summary>Total count of movements for this asset.</summary>
    public int TotalMovements { get; set; }

    /// <summary>When the asset was first created.</summary>
    public DateTime? FirstRecordedDate { get; set; }

    /// <summary>When the last movement was recorded.</summary>
    public DateTime? LastModifiedDate { get; set; }
}

/// <summary>
/// Represents a single movement/audit entry in the asset's history.
/// Contains complete information about the movement and who recorded it.
/// </summary>
public sealed class AssetHistoryEntry
{
    /// <summary>Type of movement (enumeration value).</summary>
    public int MovementType { get; set; }

    /// <summary>The name/type of the movement (e.g., "Transferred", "Received").</summary>
    public string? MovementTypeName { get; set; }

    /// <summary>Department the asset moved from.</summary>
    public string? FromDepartment { get; set; }

    /// <summary>Department the asset moved to.</summary>
    public string? ToDepartment { get; set; }

    /// <summary>Location the asset moved from.</summary>
    public string? FromLocation { get; set; }

    /// <summary>Location the asset moved to.</summary>
    public string? ToLocation { get; set; }

    /// <summary>When the movement occurred (business time).</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>User ID who recorded this movement (audit trail).</summary>
    public string? UserId { get; set; }

    /// <summary>When this record was created in the system.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>User ID who last modified this record.</summary>
    public string? ModifiedBy { get; set; }

    /// <summary>When this record was last modified.</summary>
    public DateTime? ModifiedAt { get; set; }

    /// <summary>Additional notes or comments about this movement.</summary>
    public string? Notes { get; set; }
}
