namespace SmartOpsAz.IntegrationEvents.Events;

/// <summary>
/// Integration event published when an inventory asset is updated.
/// Used for event-driven propagation to DashboardService read models.
/// </summary>
public sealed class InventoryAssetUpdatedV1 : IntegrationEventBase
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
    /// Updated device name.
    /// </summary>
    public string DeviceName { get; set; } = null!;

    /// <summary>
    /// Updated device type.
    /// </summary>
    public string? DeviceType { get; set; }

    /// <summary>
    /// Updated status: 0=Available, 1=InUse, 2=Maintenance, 3=Offline, 4=Retired.
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// Timestamp when the asset was last updated.
    /// </summary>
    public DateTimeOffset UpdatedAtUtc { get; set; }
}
