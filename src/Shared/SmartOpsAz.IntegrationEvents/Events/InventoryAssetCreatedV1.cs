namespace SmartOpsAz.IntegrationEvents.Events;

/// <summary>
/// Integration event published when a new inventory asset is created.
/// Used for event-driven propagation to DashboardService read models.
/// </summary>
public sealed class InventoryAssetCreatedV1 : IntegrationEventBase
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
    /// Unique serial number for the asset.
    /// </summary>
    public string SerialNumber { get; set; } = null!;

    /// <summary>
    /// Human-readable name of the asset.
    /// </summary>
    public string DeviceName { get; set; } = null!;

    /// <summary>
    /// Type of device/asset.
    /// </summary>
    public string? DeviceType { get; set; }

    /// <summary>
    /// Current status: 0=Available, 1=InUse, 2=Maintenance, 3=Offline, 4=Retired.
    /// </summary>
    public int Status { get; set; } = 0;

    /// <summary>
    /// UTC timestamp when asset was created.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; set; }
}
