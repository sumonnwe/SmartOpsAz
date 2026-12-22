using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace InventoryService.Infrastructure.Messaging.Consumers;

/// <summary>
/// Consumes DeviceOfflineV1 events from DeviceService.
/// Logs device offline status for inventory tracking.
/// </summary>
public sealed class DeviceOfflineConsumer : IConsumer<DeviceOfflineV1>
{
    private readonly ILogger<DeviceOfflineConsumer> _logger;

    public DeviceOfflineConsumer(ILogger<DeviceOfflineConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<DeviceOfflineV1> context)
    {
        var @event = context.Message;

        try
        {
            _logger.LogInformation(
                "Received DeviceOfflineV1 event: DeviceId={DeviceId}, DeviceCode={DeviceCode}, LinkedAssetId={LinkedAssetId}, CorrelationId={CorrelationId}",
                @event.DeviceId, @event.DeviceCode, @event.LinkedAssetId, @event.CorrelationId);

            // TODO: Implement business logic to update inventory status to offline
            // - Find inventory item by device reference
            // - Update status to offline
            // - Log the state change

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error processing DeviceOfflineV1 event: DeviceId={DeviceId}",
                @event.DeviceId);
            throw;
        }
    }
}
