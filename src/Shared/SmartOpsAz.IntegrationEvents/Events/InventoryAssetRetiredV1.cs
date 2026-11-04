namespace SmartOpsAz.IntegrationEvents.Events;

/// <summary>
/// Integration event published when an inventory asset is retired/decommissioned.
/// Used for event-driven propagation to DashboardService read models.
/// </summary>
public sealed class InventoryAssetRetiredV1 : IntegrationEventBase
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
    /// Serial number of the asset.
    /// </summary>
    public string SerialNumber { get; set; } = null!;

    /// <summary>
    /// Reason for retirement.
    /// </summary>
    public string? RetirementReason { get; set; }

    /// <summary>
    /// Timestamp when the asset was retired.
    /// </summary>
    public DateTimeOffset RetiredAtUtc { get; set; }
}
