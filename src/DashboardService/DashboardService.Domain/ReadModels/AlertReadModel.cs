namespace DashboardService.Domain.ReadModels;

/// <summary>
/// Read model for alert data used in dashboard queries.
/// Persisted in Redis for fast access.
/// This is not a domain entity but a projection for read-side operations.
/// Tracks active, acknowledged, and resolved alerts for real-time dashboard metrics.
/// </summary>
public sealed record AlertReadModel
{
    /// <summary>
    /// Unique identifier for the alert.
    /// </summary>
    public Guid AlertId { get; init; }

    /// <summary>
    /// Human-readable alert title.
    /// </summary>
    public string Title { get; init; } = null!;

    /// <summary>
    /// Alert severity: 0=Information, 1=Warning, 2=Critical.
    /// </summary>
    public int Severity { get; init; }

    /// <summary>
    /// Current status: Active, Acknowledged, Resolved.
    /// </summary>
    public string Status { get; init; } = "Active";

    /// <summary>
    /// Service that originated the alert (e.g., "AlertService").
    /// </summary>
    public string SourceService { get; init; } = null!;

    /// <summary>
    /// ID of the original source event (DeviceOffline, TemperatureAlert, etc.).
    /// </summary>
    public string SourceEventId { get; init; } = null!;

    /// <summary>
    /// UTC timestamp when the alert was created.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; init; }

    /// <summary>
    /// UTC timestamp when the alert was acknowledged (if acknowledged).
    /// </summary>
    public DateTimeOffset? AcknowledgedAtUtc { get; init; }

    /// <summary>
    /// User ID who acknowledged the alert (if acknowledged).
    /// </summary>
    public string? AcknowledgedByUserId { get; init; }

    /// <summary>
    /// UTC timestamp when the alert was resolved (if resolved).
    /// </summary>
    public DateTimeOffset? ResolvedAtUtc { get; init; }

    /// <summary>
    /// User ID who resolved the alert (if resolved). May be "System" for automated resolution.
    /// </summary>
    public string? ResolvedByUserId { get; init; }

    /// <summary>
    /// Optional notes about the resolution.
    /// </summary>
    public string? ResolutionNotes { get; init; }

    /// <summary>
    /// UTC timestamp when this read model was last updated.
    /// </summary>
    public DateTimeOffset UpdatedAtUtc { get; init; }

    /// <summary>
    /// Event version for idempotent processing.
    /// </summary>
    public int EventVersion { get; init; } = 1;
}
