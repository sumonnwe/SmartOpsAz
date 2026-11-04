namespace AccessMonitoringService.Contracts.AccessLogs;

public sealed class RecordDoorAccessRequest
{
    public string DoorId { get; init; } = null!;
    public string DoorName { get; init; } = null!;
    public string? CardId { get; init; }
    public string? UserId { get; init; }
    public string? PersonName { get; init; }
    public int AccessType { get; init; }
    public DateTime AccessTime { get; init; }
    public string? Location { get; init; }
    public string? Notes { get; init; }
}
