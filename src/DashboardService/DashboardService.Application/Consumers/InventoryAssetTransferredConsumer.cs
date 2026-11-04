using DashboardService.Domain.ReadModels;
using DashboardService.Infrastructure.Redis;
using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace DashboardService.Application.Consumers;

/// <summary>
/// Consumes InventoryAssetTransferredV1 events and updates asset location in read models.
/// </summary>
public sealed class InventoryAssetTransferredConsumer : IConsumer<InventoryAssetTransferredV1>
{
    private readonly IRedisProjectionStore _projectionStore;
    private readonly ILogger<InventoryAssetTransferredConsumer> _logger;

    public InventoryAssetTransferredConsumer(
        IRedisProjectionStore projectionStore,
        ILogger<InventoryAssetTransferredConsumer> logger)
    {
        _projectionStore = projectionStore ?? throw new ArgumentNullException(nameof(projectionStore));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Consume(ConsumeContext<InventoryAssetTransferredV1> context)
    {
        var @event = context.Message;

        try
        {
            _logger.LogInformation(
                "Consuming InventoryAssetTransferredV1 event. AssetId={AssetId}, Tag={Tag}, FromLocation={From}, ToLocation={To}, CorrelationId={CorrelationId}",
                @event.AssetId, @event.AssetTag, @event.PreviousLocation, @event.NewLocation, @event.CorrelationId);

            // Get existing asset
            var existing = await _projectionStore.GetAssetAsync(@event.AssetId);
            if (existing == null)
            {
                _logger.LogWarning(
                    "Asset not found in read model. Cannot update transfer. AssetId={AssetId}",
                    @event.AssetId);
                return;
            }

            // Update asset location
            existing.Location = @event.NewLocation;
            existing.Status = @event.Status;
            existing.UpdatedAtUtc = @event.TransferredAtUtc;

            await _projectionStore.UpdateAssetAsync(existing);

            _logger.LogInformation(
                "Successfully updated asset location in read model. AssetId={AssetId}",
                @event.AssetId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error consuming InventoryAssetTransferredV1 event. AssetId={AssetId}, CorrelationId={CorrelationId}",
                @event.AssetId, @event.CorrelationId);
            throw;
        }
    }
}
