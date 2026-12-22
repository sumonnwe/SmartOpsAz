using MediatR;

namespace AccessMonitoringService.Application.Queries;

public class GetDoorAuditLogQuery : IRequest<List<DoorAccessAuditDto>>
{
    public string DoorId { get; set; } = string.Empty;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

public class DoorAccessAuditDto
{
    public string Id { get; set; } = string.Empty;
    public string DoorId { get; set; } = string.Empty;
    public string AccessBy { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty; // opened, closed, locked, unlocked
    public DateTime AccessAt { get; set; }
}