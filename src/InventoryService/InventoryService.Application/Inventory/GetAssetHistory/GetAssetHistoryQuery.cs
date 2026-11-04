using System;
using MediatR;

namespace InventoryService.Application.Inventory.GetAssetHistory;

/// <summary>
/// Query to retrieve the complete audit trail/history for a specific asset.
/// Returns a detailed result containing all movements with audit information.
/// </summary>
public sealed class GetAssetHistoryQuery : IRequest<AssetHistoryResult>
{
    /// <summary>The ID of the inventory item to retrieve history for.</summary>
    public Guid InventoryId { get; init; }
}
