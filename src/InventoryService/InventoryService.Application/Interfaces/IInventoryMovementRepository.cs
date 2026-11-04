using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace InventoryService.Application.Interfaces;

/// <summary>
/// Repository interface for managing inventory movement history and audit trails.
/// Provides methods to record and retrieve inventory movements with comprehensive audit information.
/// </summary>
public interface IInventoryMovementRepository
{
    /// <summary>
    /// Adds a new movement record for an inventory item with audit trail information.
    /// </summary>
    /// <param name="inventoryId">The ID of the inventory item being moved.</param>
    /// <param name="movementType">The type of movement (e.g., Transferred, Received, etc).</param>
    /// <param name="fromDepartment">The department the item is being moved from.</param>
    /// <param name="toDepartment">The department the item is being moved to.</param>
    /// <param name="fromLocation">The location the item is being moved from.</param>
    /// <param name="toLocation">The location the item is being moved to.</param>
    /// <param name="occurredAt">When the movement occurred.</param>
    /// <param name="userId">The user ID who recorded this movement (optional audit trail info).</param>
    /// <param name="notes">Additional notes or comments about the movement.</param>
    /// <param name="cancellationToken">Cancellation token for async operation.</param>
    Task AddAsync(
        Guid inventoryId,
        int movementType,
        string? fromDepartment,
        string? toDepartment,
        string? fromLocation,
        string? toLocation,
        DateTime occurredAt,
        string? userId = null,
        string? notes = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all movements for a specific inventory item, ordered by occurrence date.
    /// </summary>
    /// <param name="inventoryId">The ID of the inventory item to retrieve movements for.</param>
    /// <param name="cancellationToken">Cancellation token for async operation.</param>
    /// <returns>A list of movement tuples containing movement details.</returns>
    Task<List<(int MovementType, string? FromDepartment, string? ToDepartment, string? FromLocation, string? ToLocation, DateTime OccurredAt)>>
        GetByInventoryIdAsync(Guid inventoryId, CancellationToken cancellationToken);

    /// <summary>
    /// Retrieves the complete audit trail/history for a specific asset with all details.
    /// </summary>
    /// <param name="assetId">The ID of the asset to retrieve history for.</param>
    /// <param name="cancellationToken">Cancellation token for async operation.</param>
    /// <returns>A list of movement DTOs with complete audit information including user IDs and timestamps.</returns>
    Task<List<AssetHistoryDto>> GetAssetHistoryAsync(Guid assetId, CancellationToken cancellationToken);

    /// <summary>
    /// Retrieves audit trail entries for a specific user within a date range.
    /// </summary>
    /// <param name="userId">The user ID to filter by.</param>
    /// <param name="startDate">Start of the date range (UTC).</param>
    /// <param name="endDate">End of the date range (UTC).</param>
    /// <param name="cancellationToken">Cancellation token for async operation.</param>
    /// <returns>A list of movement DTOs filtered by user and date range.</returns>
    Task<List<AssetHistoryDto>> GetHistoryByUserIdAsync(
        string userId,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken);

    /// <summary>
    /// Counts the total number of movements for an inventory item.
    /// </summary>
    /// <param name="inventoryId">The ID of the inventory item.</param>
    /// <param name="cancellationToken">Cancellation token for async operation.</param>
    /// <returns>The count of movements for the given inventory item.</returns>
    Task<int> GetMovementCountAsync(Guid inventoryId, CancellationToken cancellationToken);
}

/// <summary>
/// Data transfer object for asset movement history with complete audit information.
/// </summary>
public sealed class AssetHistoryDto
{
    /// <summary>The type of movement.</summary>
    public int MovementType { get; set; }

    /// <summary>Department moved from.</summary>
    public string? FromDepartment { get; set; }

    /// <summary>Department moved to.</summary>
    public string? ToDepartment { get; set; }

    /// <summary>Location moved from.</summary>
    public string? FromLocation { get; set; }

    /// <summary>Location moved to.</summary>
    public string? ToLocation { get; set; }

    /// <summary>When the movement occurred.</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>The user ID who recorded this movement.</summary>
    public string? UserId { get; set; }

    /// <summary>When this record was created in the system.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>User ID who last modified this record.</summary>
    public string? ModifiedBy { get; set; }

    /// <summary>When this record was last modified.</summary>
    public DateTime? ModifiedAt { get; set; }

    /// <summary>Additional notes about the movement.</summary>
    public string? Notes { get; set; }
}
