using DashboardService.Domain.ReadModels;
using DashboardService.Infrastructure.Redis;
using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace DashboardService.Application.Consumers;

/// <summary>
/// Consumes InventoryAssetMaintainedV1 events and updates asset read models.
/// Sets asset status to Maintenance (2) and records the maintenance timestamp.
/// </summary>
public class InventoryAssetMaintainedConsumer : IConsumer<InventoryAssetMaintainedV1>
{
    private readonly IRedisProjectionStore _projectionStore;
    private readonly ILogger<InventoryAssetMaintainedConsumer> _logger;

    public InventoryAssetMaintainedConsumer(
        IRedisProjectionStore projectionStore,
        ILogger<InventoryAssetMaintainedConsumer> logger)
    {
        _projectionStore = projectionStore;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<InventoryAssetMaintainedV1> context)
    {
        try
        {
            var evt = context.Message;
            _logger.LogInformation(
                "Processing InventoryAssetMaintained event for AssetId: {AssetId}, CorrelationId: {CorrelationId}",
                evt.AssetId,
                evt.CorrelationId);

            // Check if asset already exists
            var existingAsset = await _projectionStore.GetAssetAsync(evt.AssetId);
            if (existingAsset == null)
            {
                _logger.LogWarning(
                    "Asset not found for InventoryAssetMaintained event, AssetId: {AssetId}, CorrelationId: {CorrelationId}",
                    evt.AssetId,
                    evt.CorrelationId);
                return;
            }

            // Update asset to maintenance status
            var updatedAsset = new AssetReadModel
            {
                AssetId = evt.AssetId,
                AssetTag = existingAsset.AssetTag,
                SerialNumber = existingAsset.SerialNumber,
                DeviceName = evt.DeviceName,
                DeviceType = existingAsset.DeviceType,
                Status = 2, // Maintenance status
                Department = existingAsset.Department,
                Location = existingAsset.Location,
                CreatedAtUtc = existingAsset.CreatedAtUtc,
                UpdatedAtUtc = evt.MaintainedAtUtc,
                IsDeleted = false
            };

            await _projectionStore.UpdateAssetAsync(updatedAsset);

            _logger.LogInformation(
                "Asset maintenance recorded, AssetId: {AssetId}, UpdatedAtUtc: {UpdatedAtUtc}, CorrelationId: {CorrelationId}",
                evt.AssetId,
                evt.MaintainedAtUtc,
                evt.CorrelationId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error processing InventoryAssetMaintained event for AssetId: {AssetId}, CorrelationId: {CorrelationId}",
                context.Message.AssetId,
                context.Message.CorrelationId);
            throw;
        }
    }
}
