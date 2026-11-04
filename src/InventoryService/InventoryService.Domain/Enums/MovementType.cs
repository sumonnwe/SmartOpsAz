namespace InventoryService.Domain.Enums;

/// <summary>
/// Enumeration of possible inventory movement types.
/// Defines all the different types of movements that can be recorded in the audit trail.
/// </summary>
public enum MovementType
{
    /// <summary>Asset assigned to a department (initial intake).</summary>
    DepartmentAssigned = 0,

    /// <summary>Asset transferred between departments.</summary>
    DepartmentTransferred = 1,

    /// <summary>Asset transferred between locations within the same or different department.</summary>
    LocationTransferred = 2,

    /// <summary>Asset received from external source.</summary>
    Received = 3,

    /// <summary>Asset returned from user/department.</summary>
    Returned = 4,

    /// <summary>Asset marked as damaged and removed from circulation.</summary>
    Damaged = 5,

    /// <summary>Asset marked as lost.</summary>
    Lost = 6,

    /// <summary>Asset disposed/decommissioned.</summary>
    Disposed = 7,

    /// <summary>Asset repaired and returned to service.</summary>
    Repaired = 8,

    /// <summary>Asset status changed (e.g., active to inactive).</summary>
    StatusChanged = 9,

    /// <summary>Asset information was updated/corrected.</summary>
    Updated = 10,

    /// <summary>Audit record of asset existence/verification.</summary>
    Audited = 11
}
