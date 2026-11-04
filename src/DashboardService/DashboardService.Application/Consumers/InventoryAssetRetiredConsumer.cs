using DashboardService.Domain.ReadModels;
using DashboardService.Infrastructure.Redis;
using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace DashboardService.Application.Consumers;

/// <summary>
/// Consumes InventoryAssetRetiredV1 events and marks assets as deleted in read models.
/// </summary>
public sealed class InventoryAssetRetiredConsumer : IConsumer<InventoryAssetRetiredV1>
{
    private readonly IRedisProjectionStore _projectionStore;
    private readonly ILogger<InventoryAssetRetiredConsumer> _logger;

    public InventoryAssetRetiredConsumer(
        IRedisProjectionStore projectionStore,
        ILogger<InventoryAssetRetiredConsumer> logger)
    {
        _projectionStore = projectionStore ?? throw new ArgumentNullException(nameof(projectionStore));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Consume(ConsumeContext<InventoryAssetRetiredV1> context)
    {
        var @event = context.Message;

        try
        {
            _logger.LogInformation(
                "Consuming InventoryAssetRetiredV1 event. AssetId={AssetId}, Tag={Tag}, Reason={Reason}, CorrelationId={CorrelationId}",
                @event.AssetId, @event.AssetTag, @event.RetirementReason, @event.CorrelationId);

            // Get existing asset
            var existing = await _projectionStore.GetAssetAsync(@event.AssetId);
            if (existing == null)
            {
                _logger.LogWarning(
                    "Asset not found in read model. Cannot retire. AssetId={AssetId}",
                    @event.AssetId);
                return;
            }

            // Mark asset as deleted/retired
            existing.IsDeleted = true;
            existing.UpdatedAtUtc = @event.RetiredAtUtc;

            await _projectionStore.UpdateAssetAsync(existing);

            _logger.LogInformation(
                "Successfully marked asset as retired in read model. AssetId={AssetId}",
                @event.AssetId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error consuming InventoryAssetRetiredV1 event. AssetId={AssetId}, CorrelationId={CorrelationId}",
                @event.AssetId, @event.CorrelationId);
            throw;
        }
    }
}
