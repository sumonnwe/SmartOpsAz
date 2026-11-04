namespace AccessMonitoringService.Domain.Events;

public sealed class UnauthorizedAccessDetectedEvent
{
    public Guid AccessLogId { get; init; }
    public string DoorId { get; init; } = null!;
    public string DoorName { get; init; } = null!;
    public string? CardId { get; init; }
    public DateTime AccessTime { get; init; }
    public int AccessType { get; init; }
}
