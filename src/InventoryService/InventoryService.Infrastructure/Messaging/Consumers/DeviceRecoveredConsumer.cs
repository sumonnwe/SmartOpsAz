using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace InventoryService.Infrastructure.Messaging.Consumers;

/// <summary>
/// Consumes DeviceRecoveredV1 events from DeviceService.
/// Logs device recovery status for inventory tracking.
/// </summary>
public sealed class DeviceRecoveredConsumer : IConsumer<DeviceRecoveredV1>
{
    private readonly ILogger<DeviceRecoveredConsumer> _logger;

    public DeviceRecoveredConsumer(ILogger<DeviceRecoveredConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<DeviceRecoveredV1> context)
    {
        var @event = context.Message;

        try
        {
            _logger.LogInformation(
                "Received DeviceRecoveredV1 event: DeviceId={DeviceId}, DeviceCode={DeviceCode}, LinkedAssetId={LinkedAssetId}, CorrelationId={CorrelationId}",
                @event.DeviceId, @event.DeviceCode, @event.LinkedAssetId, @event.CorrelationId);

            // TODO: Implement business logic to update inventory status to online/recovered
            // - Find inventory item by device reference
            // - Update status to recovered
            // - Log the state change

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error processing DeviceRecoveredV1 event: DeviceId={DeviceId}",
                @event.DeviceId);
            throw;
        }
    }
}
