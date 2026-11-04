namespace SmartOpsAz.IntegrationEvents.Events;

/// <summary>
/// Integration event published when an inventory asset is transferred to a new location.
/// Used for event-driven propagation to DashboardService read models.
/// </summary>
public sealed class InventoryAssetTransferredV1 : IntegrationEventBase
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
    /// Previous location of the asset.
    /// </summary>
    public string? PreviousLocation { get; set; }

    /// <summary>
    /// New location of the asset.
    /// </summary>
    public string? NewLocation { get; set; }

    /// <summary>
    /// Current status of the asset.
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// Timestamp when the asset was transferred.
    /// </summary>
    public DateTimeOffset TransferredAtUtc { get; set; }
}
