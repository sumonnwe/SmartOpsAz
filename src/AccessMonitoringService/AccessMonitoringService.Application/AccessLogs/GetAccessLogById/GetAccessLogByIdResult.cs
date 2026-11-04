namespace AccessMonitoringService.Application.AccessLogs.GetAccessLogById;

public sealed class GetAccessLogByIdResult
{
    public Guid Id { get; init; }
    public string DoorId { get; init; } = null!;
    public string DoorName { get; init; } = null!;
    public string? CardId { get; init; }
    public string? UserId { get; init; }
    public string? PersonName { get; init; }
    public int AccessType { get; init; }
    public DateTime AccessTime { get; init; }
    public string? Location { get; init; }
    public bool IsAlertGenerated { get; init; }
    public DateTime CreatedAt { get; init; }
}
