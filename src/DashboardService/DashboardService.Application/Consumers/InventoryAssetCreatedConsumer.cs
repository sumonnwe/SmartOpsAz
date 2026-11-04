using DashboardService.Domain.ReadModels;
using DashboardService.Infrastructure.Redis;
using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace DashboardService.Application.Consumers;

/// <summary>
/// Consumes InventoryAssetCreatedV1 events and creates asset read models.
/// Implements idempotent processing to handle duplicate events.
/// </summary>
public sealed class InventoryAssetCreatedConsumer : IConsumer<InventoryAssetCreatedV1>
{
    private readonly IRedisProjectionStore _projectionStore;
    private readonly ILogger<InventoryAssetCreatedConsumer> _logger;

    public InventoryAssetCreatedConsumer(
        IRedisProjectionStore projectionStore,
        ILogger<InventoryAssetCreatedConsumer> logger)
    {
        _projectionStore = projectionStore ?? throw new ArgumentNullException(nameof(projectionStore));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Consume(ConsumeContext<InventoryAssetCreatedV1> context)
    {
        var @event = context.Message;

        try
        {
            _logger.LogInformation(
                "Consuming InventoryAssetCreatedV1 event. AssetId={AssetId}, Tag={Tag}, Name={Name}, CorrelationId={CorrelationId}",
                @event.AssetId, @event.AssetTag, @event.DeviceName, @event.CorrelationId);

            // Idempotency check: if asset already exists, don't recreate it
            var existing = await _projectionStore.GetAssetAsync(@event.AssetId);
            if (existing != null)
            {
                _logger.LogInformation(
                    "Asset already exists in read model. Skipping creation. AssetId={AssetId}",
                    @event.AssetId);
                return;
            }

            // Create new asset read model
            var asset = new AssetReadModel
            {
                AssetId = @event.AssetId,
                AssetTag = @event.AssetTag,
                SerialNumber = string.Empty,
                DeviceName = @event.DeviceName,
                DeviceType = @event.DeviceType,
                Status = @event.Status,
                Department = null,
                Location = null,
                CreatedAtUtc = @event.CreatedAtUtc,
                UpdatedAtUtc = @event.CreatedAtUtc,
                IsDeleted = false
            };

            await _projectionStore.UpdateAssetAsync(asset);

            _logger.LogInformation(
                "Successfully created asset read model. AssetId={AssetId}",
                @event.AssetId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error consuming InventoryAssetCreatedV1 event. AssetId={AssetId}, CorrelationId={CorrelationId}",
                @event.AssetId, @event.CorrelationId);
            throw;
        }
    }
}

