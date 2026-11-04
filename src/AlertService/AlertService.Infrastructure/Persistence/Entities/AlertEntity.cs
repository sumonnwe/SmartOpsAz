using AlertService.Domain.Enums;

namespace AlertService.Infrastructure.Persistence.Entities;

/// <summary>
/// Entity for alert persistence.
/// </summary>
public sealed class AlertEntity
{
    public Guid Id { get; set; }
    public int Source { get; set; } // AlertSource as int
    public Guid SourceEventId { get; set; }
    public string SourceService { get; set; } = null!;
    public int Severity { get; set; } // AlertSeverity as int
    public int Status { get; set; } // AlertStatus as int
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
    public bool IsPublished { get; set; }
}