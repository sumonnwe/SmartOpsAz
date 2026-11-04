namespace DashboardService.Application.Interfaces;

public interface IDashboardProjectionService
{
    Task UpdateDeviceStatusProjectionAsync(string deviceId, string status, CancellationToken cancellationToken = default);
    Task UpdateMaintenanceOverdueProjectionAsync(string deviceId, int daysOverdue, CancellationToken cancellationToken = default);
    Task<DashboardSummaryDto> GetDashboardSummaryAsync(CancellationToken cancellationToken = default);
}

public class DashboardSummaryDto
{
    public int TotalDevices { get; set; }
    public int OnlineDevices { get; set; }
    public int OfflineDevices { get; set; }
    public int ActiveAlerts { get; set; }
    public int MaintenanceOverdue { get; set; }
    public List<WidgetDto> Widgets { get; set; } = new();
}

public class WidgetDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public object Data { get; set; } = new();
}