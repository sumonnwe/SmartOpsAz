using MassTransit;
using DashboardService.Application.Interfaces; 
using Microsoft.Extensions.Logging;

namespace DashboardService.Application.Consumers;

public record DeviceStatusChangedEvent
{
    public string DeviceId { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public DateTime ChangedAt { get; init; }
}

public class DeviceStatusChangedConsumer : IConsumer<DeviceStatusChangedEvent>
{
    private readonly IDashboardProjectionService _projectionService;
    private readonly ILogger<DeviceStatusChangedConsumer> _logger;

    public DeviceStatusChangedConsumer(
        IDashboardProjectionService projectionService,
        ILogger<DeviceStatusChangedConsumer> logger)
    {
        _projectionService = projectionService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<DeviceStatusChangedEvent> context)
    {
        _logger.LogInformation(
            "Device status changed - DeviceId: {DeviceId}, Status: {Status}",
            context.Message.DeviceId,
            context.Message.Status);

        await _projectionService.UpdateDeviceStatusProjectionAsync(
            context.Message.DeviceId,
            context.Message.Status,
            context.CancellationToken);
    }
}