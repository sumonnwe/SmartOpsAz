using InventoryService.Domain.Enums;

namespace InventoryService.Application.Common.Helpers;

/// <summary>
/// Helper class for converting between MovementType enum values and their display names.
/// </summary>
public static class MovementTypeHelper
{
    /// <summary>
    /// Gets the display name for a movement type.
    /// </summary>
    /// <param name="movementType">The movement type value.</param>
    /// <returns>The human-readable name of the movement type.</returns>
    public static string GetDisplayName(int movementType)
    {
        return movementType switch
        {
            (int)MovementType.DepartmentAssigned => "Department Assigned",
            (int)MovementType.DepartmentTransferred => "Department Transferred",
            (int)MovementType.LocationTransferred => "Location Transferred",
            (int)MovementType.Received => "Received",
            (int)MovementType.Returned => "Returned",
            (int)MovementType.Damaged => "Damaged",
            (int)MovementType.Lost => "Lost",
            (int)MovementType.Disposed => "Disposed",
            (int)MovementType.Repaired => "Repaired",
            (int)MovementType.StatusChanged => "Status Changed",
            (int)MovementType.Updated => "Information Updated",
            (int)MovementType.Audited => "Audited",
            _ => "Unknown"
        };
    }

    /// <summary>
    /// Tries to parse a string value to a MovementType enum value.
    /// </summary>
    /// <param name="value">The string value to parse.</param>
    /// <param name="result">The parsed MovementType value, if successful.</param>
    /// <returns>True if parsing was successful, false otherwise.</returns>
    public static bool TryParse(string value, out MovementType result)
    {
        return System.Enum.TryParse(value, true, out result);
    }

    /// <summary>
    /// Gets all available movement types with their display names.
    /// </summary>
    /// <returns>A dictionary mapping movement type values to their display names.</returns>
    public static Dictionary<int, string> GetAllMovementTypes()
    {
        return new Dictionary<int, string>
        {
            { (int)MovementType.DepartmentAssigned, "Department Assigned" },
            { (int)MovementType.DepartmentTransferred, "Department Transferred" },
            { (int)MovementType.LocationTransferred, "Location Transferred" },
            { (int)MovementType.Received, "Received" },
            { (int)MovementType.Returned, "Returned" },
            { (int)MovementType.Damaged, "Damaged" },
            { (int)MovementType.Lost, "Lost" },
            { (int)MovementType.Disposed, "Disposed" },
            { (int)MovementType.Repaired, "Repaired" },
            { (int)MovementType.StatusChanged, "Status Changed" },
            { (int)MovementType.Updated, "Information Updated" },
            { (int)MovementType.Audited, "Audited" }
        };
    }
}
