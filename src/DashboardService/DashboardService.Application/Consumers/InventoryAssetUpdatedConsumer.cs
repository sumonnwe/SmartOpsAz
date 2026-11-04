using DashboardService.Domain.ReadModels;
using DashboardService.Infrastructure.Redis;
using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace DashboardService.Application.Consumers;

/// <summary>
/// Consumes InventoryAssetUpdatedV1 events and updates asset read models.
/// </summary>
public sealed class InventoryAssetUpdatedConsumer : IConsumer<InventoryAssetUpdatedV1>
{
    private readonly IRedisProjectionStore _projectionStore;
    private readonly ILogger<InventoryAssetUpdatedConsumer> _logger;

    public InventoryAssetUpdatedConsumer(
        IRedisProjectionStore projectionStore,
        ILogger<InventoryAssetUpdatedConsumer> logger)
    {
        _projectionStore = projectionStore ?? throw new ArgumentNullException(nameof(projectionStore));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Consume(ConsumeContext<InventoryAssetUpdatedV1> context)
    {
        var @event = context.Message;

        try
        {
            _logger.LogInformation(
                "Consuming InventoryAssetUpdatedV1 event. AssetId={AssetId}, Tag={Tag}, CorrelationId={CorrelationId}",
                @event.AssetId, @event.AssetTag, @event.CorrelationId);

            // Get existing asset
            var existing = await _projectionStore.GetAssetAsync(@event.AssetId);
            if (existing == null)
            {
                _logger.LogWarning(
                    "Asset not found in read model. Cannot update. AssetId={AssetId}",
                    @event.AssetId);
                return;
            }

            // Update asset read model
            existing.DeviceName = @event.DeviceName;
            existing.DeviceType = @event.DeviceType;
            existing.Status = @event.Status;
            existing.UpdatedAtUtc = @event.UpdatedAtUtc;

            await _projectionStore.UpdateAssetAsync(existing);

            _logger.LogInformation(
                "Successfully updated asset read model. AssetId={AssetId}",
                @event.AssetId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error consuming InventoryAssetUpdatedV1 event. AssetId={AssetId}, CorrelationId={CorrelationId}",
                @event.AssetId, @event.CorrelationId);
            throw;
        }
    }
}
