using MassTransit;
using DashboardService.Application.Interfaces; 
using Microsoft.Extensions.Logging;

namespace DashboardService.Application.Consumers;

public record MaintenanceOverdueEvent
{
    public string DeviceId { get; init; } = string.Empty;
    public int DaysOverdue { get; init; }
    public string MaintenanceType { get; init; } = string.Empty;
}

public class MaintenanceOverdueConsumer : IConsumer<MaintenanceOverdueEvent>
{
    private readonly IDashboardProjectionService _projectionService;
    private readonly ILogger<MaintenanceOverdueConsumer> _logger;

    public MaintenanceOverdueConsumer(
        IDashboardProjectionService projectionService,
        ILogger<MaintenanceOverdueConsumer> logger)
    {
        _projectionService = projectionService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<MaintenanceOverdueEvent> context)
    {
        _logger.LogWarning(
            "Maintenance overdue - DeviceId: {DeviceId}, DaysOverdue: {DaysOverdue}",
            context.Message.DeviceId,
            context.Message.DaysOverdue);

        await _projectionService.UpdateMaintenanceOverdueProjectionAsync(
            context.Message.DeviceId,
            context.Message.DaysOverdue,
            context.CancellationToken);
    }
}