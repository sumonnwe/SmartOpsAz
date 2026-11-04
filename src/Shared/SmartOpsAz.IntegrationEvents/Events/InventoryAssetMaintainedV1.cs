namespace SmartOpsAz.IntegrationEvents.Events;

/// <summary>
/// Integration event published when an inventory asset is placed into maintenance.
/// Used for event-driven propagation to DashboardService read models.
/// </summary>
public sealed class InventoryAssetMaintainedV1 : IntegrationEventBase
{
    /// <summary>
    /// Unique identifier for the asset.
    /// </summary>
    public Guid AssetId { get; set; }

    /// <summary>
    /// Asset tag/identifier for tracking.
    /// </summary>
    public string AssetTag { get; set; } = null!;

    /// <summary>
    /// Device name of the asset.
    /// </summary>
    public string DeviceName { get; set; } = null!;

    /// <summary>
    /// Reason for maintenance.
    /// </summary>
    public string? MaintenanceReason { get; set; }

    /// <summary>
    /// Expected completion timestamp for maintenance.
    /// </summary>
    public DateTimeOffset? ExpectedCompletionAtUtc { get; set; }

    /// <summary>
    /// Timestamp when maintenance was initiated.
    /// </summary>
    public DateTimeOffset MaintainedAtUtc { get; set; }
}
