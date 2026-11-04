using MediatR;
using AccessMonitoringService.Domain.Enums;

namespace AccessMonitoringService.Application.AccessLogs.RecordDoorAccess;

public sealed class RecordDoorAccessCommand : IRequest<RecordDoorAccessResult>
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
