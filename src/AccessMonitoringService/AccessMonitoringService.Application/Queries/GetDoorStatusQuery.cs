using MediatR;

namespace AccessMonitoringService.Application.Queries;

public class GetDoorStatusQuery : IRequest<DoorStatusDto?>
{
    public string DoorId { get; set; } = string.Empty;
}

public class DoorStatusDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty; // locked, unlocked
    public DateTime LastStatusChangeAt { get; set; }
    public string? LastAccessBy { get; set; }
}