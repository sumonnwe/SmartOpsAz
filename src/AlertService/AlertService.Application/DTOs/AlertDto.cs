using AlertService.Domain.Enums;

namespace AlertService.Application.DTOs;

/// <summary>
/// Data transfer object for alert responses.
/// </summary>
public sealed class AlertDto
{
    public Guid AlertId { get; set; }
    public AlertSource Source { get; set; }
    public AlertSeverity Severity { get; set; }
    public AlertStatus Status { get; set; }
    public string Title { get; set; } = null!;
    public string Message { get; set; } = null!;
    public Guid? RelatedDeviceId { get; set; }
    public Guid? RelatedSensorId { get; set; }
    public Guid? RelatedAssetId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? AcknowledgedAtUtc { get; set; }
    public string? AcknowledgedByUserId { get; set; }
    public DateTimeOffset? ResolvedAtUtc { get; set; }
    public string? ResolvedByUserId { get; set; }
    public string? ResolutionNotes { get; set; }
}