namespace AccessMonitoringService.Application.AccessLogs.RecordDoorAccess;

public sealed class RecordDoorAccessResult
{
    public Guid LogId { get; init; }
    public string DoorId { get; init; } = null!;
    public int AccessType { get; init; }
    public DateTime AccessTime { get; init; }
}
