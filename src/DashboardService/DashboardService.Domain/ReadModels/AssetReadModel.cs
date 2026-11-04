namespace DashboardService.Domain.ReadModels;

/// <summary>
/// Read model for inventory asset data used in dashboard queries.
/// Persisted in Redis for fast access.
/// This is not a domain entity but a projection for read-side operations.
/// </summary>
public sealed class AssetReadModel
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
    /// Type of asset (e.g., "Monitor", "Pump", "Bed").
    /// </summary>
    public string? DeviceType { get; set; }

    /// <summary>
    /// Current status: 0=Available, 1=InUse, 2=Maintenance, 3=Offline, 4=Retired.
    /// </summary>
    public int Status { get; set; } = 0;

    /// <summary>
    /// Department name/identifier the asset is assigned to.
    /// </summary>
    public string? Department { get; set; }

    /// <summary>
    /// Location where the asset is currently located.
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// UTC timestamp when asset was created.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; set; }

    /// <summary>
    /// UTC timestamp when asset was last updated.
    /// </summary>
    public DateTimeOffset UpdatedAtUtc { get; set; }

    /// <summary>
    /// Flag indicating if asset is deleted/retired.
    /// </summary>
    public bool IsDeleted { get; set; }
}
