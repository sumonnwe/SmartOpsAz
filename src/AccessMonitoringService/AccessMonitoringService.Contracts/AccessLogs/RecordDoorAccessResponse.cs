namespace AccessMonitoringService.Contracts.AccessLogs;

public sealed class RecordDoorAccessResponse
{
    public Guid LogId { get; init; }
    public string DoorId { get; init; } = null!;
    public int AccessType { get; init; }
    public DateTime AccessTime { get; init; }
}
