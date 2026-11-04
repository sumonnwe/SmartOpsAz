using InventoryService.Application.Interfaces;
using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace InventoryService.Infrastructure.Messaging;

/// <summary>
/// Event publisher that publishes inventory events to RabbitMQ via MassTransit.
/// </summary>
public sealed class RabbitMQEventPublisher : IEventPublisher
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<RabbitMQEventPublisher> _logger;

    public RabbitMQEventPublisher(
        IPublishEndpoint publishEndpoint,
        ILogger<RabbitMQEventPublisher> logger)
    {
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task PublishInventoryAssetCreatedAsync(
        Guid assetId,
        string assetTag,
        string serialNumber,
        string deviceName,
        string? deviceType,
        int status,
        DateTimeOffset createdAtUtc,
        Guid correlationId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var @event = new InventoryAssetCreatedV1
            {
                EventId = Guid.NewGuid(),
                EventType = "inventory.assets.created.v1",
                EventVersion = 1,
                Producer = "InventoryService",
                OccurredAtUtc = DateTimeOffset.UtcNow,
                CorrelationId = correlationId,
                AssetId = assetId,
                AssetTag = assetTag,
                SerialNumber = serialNumber,
                DeviceName = deviceName,
                DeviceType = deviceType,
                Status = status,
                CreatedAtUtc = createdAtUtc
            };

            await _publishEndpoint.Publish(@event, cancellationToken);

            _logger.LogInformation(
                "Published InventoryAssetCreatedV1 event. AssetId={AssetId}, Tag={Tag}, CorrelationId={CorrelationId}",
                assetId, assetTag, correlationId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to publish InventoryAssetCreatedV1 event. AssetId={AssetId}, Tag={Tag}",
                assetId, assetTag);
            throw;
        }
    }

    public async Task PublishInventoryAssetUpdatedAsync(
        Guid assetId,
        string assetTag,
        string deviceName,
        string? deviceType,
        int status,  
        DateTimeOffset updatedAtUtc,
        Guid correlationId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var @event = new InventoryAssetUpdatedV1
            {
                EventId = Guid.NewGuid(),
                EventType = "inventory.assets.updated.v1",
                EventVersion = 1,
                Producer = "InventoryService",
                OccurredAtUtc = DateTimeOffset.UtcNow,
                CorrelationId = correlationId,
                AssetId = assetId,
                AssetTag = assetTag,
                DeviceName = deviceName,
                DeviceType = deviceType,
                Status = status,
                UpdatedAtUtc = updatedAtUtc
            };

            await _publishEndpoint.Publish(@event, cancellationToken);

            _logger.LogInformation(
                "Published InventoryAssetUpdatedV1 event. AssetId={AssetId}, Tag={Tag}, CorrelationId={CorrelationId}",
                assetId, assetTag, correlationId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to publish InventoryAssetUpdatedV1 event. AssetId={AssetId}, Tag={Tag}",
                assetId, assetTag);
            throw;
        }
    }

    public async Task PublishInventoryAssetTransferredAsync(
        Guid assetId,
        string assetTag,
        string deviceName,
        string? previousLocation,
        string? newLocation,
        int status,
        DateTimeOffset transferredAtUtc,
        Guid correlationId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var @event = new InventoryAssetTransferredV1
            {
                EventId = Guid.NewGuid(),
                EventType = "inventory.assets.transferred.v1",
                EventVersion = 1,
                Producer = "InventoryService",
                OccurredAtUtc = DateTimeOffset.UtcNow,
                CorrelationId = correlationId,
                AssetId = assetId,
                AssetTag = assetTag,
                DeviceName = deviceName,
                PreviousLocation = previousLocation,
                NewLocation = newLocation,
                Status = status,
                TransferredAtUtc = transferredAtUtc
            };

            await _publishEndpoint.Publish(@event, cancellationToken);

            _logger.LogInformation(
                "Published InventoryAssetTransferredV1 event. AssetId={AssetId}, Tag={Tag}, CorrelationId={CorrelationId}",
                assetId, assetTag, correlationId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to publish InventoryAssetTransferredV1 event. AssetId={AssetId}, Tag={Tag}",
                assetId, assetTag);
            throw;
        }
    }

    public async Task PublishInventoryAssetRetiredAsync(
        Guid assetId,
        string assetTag,
        string deviceName,
        string serialNumber,
        string? retirementReason,
        DateTimeOffset retiredAtUtc,
        Guid correlationId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var @event = new InventoryAssetRetiredV1
            {
                EventId = Guid.NewGuid(),
                EventType = "inventory.assets.retired.v1",
                EventVersion = 1,
                Producer = "InventoryService",
                OccurredAtUtc = DateTimeOffset.UtcNow,
                CorrelationId = correlationId,
                AssetId = assetId,
                AssetTag = assetTag,
                DeviceName = deviceName,
                SerialNumber = serialNumber,
                RetirementReason = retirementReason,
                RetiredAtUtc = retiredAtUtc
            };

            await _publishEndpoint.Publish(@event, cancellationToken);

            _logger.LogInformation(
                "Published InventoryAssetRetiredV1 event. AssetId={AssetId}, Tag={Tag}, CorrelationId={CorrelationId}",
                assetId, assetTag, correlationId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to publish InventoryAssetRetiredV1 event. AssetId={AssetId}, Tag={Tag}",
                assetId, assetTag);
            throw;
        }
    }

    public async Task PublishInventoryAssetMaintainedAsync(
        Guid assetId,
        string assetTag,
        string deviceName,
        string? maintenanceReason,
        DateTimeOffset? expectedCompletionAtUtc,
        DateTimeOffset maintainedAtUtc,
        Guid correlationId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var @event = new InventoryAssetMaintainedV1
            {
                EventId = Guid.NewGuid(),
                EventType = "inventory.assets.maintained.v1",
                EventVersion = 1,
                Producer = "InventoryService",
                OccurredAtUtc = DateTimeOffset.UtcNow,
                CorrelationId = correlationId,
                AssetId = assetId,
                AssetTag = assetTag,
                DeviceName = deviceName,
                MaintenanceReason = maintenanceReason,
                ExpectedCompletionAtUtc = expectedCompletionAtUtc,
                MaintainedAtUtc = maintainedAtUtc
            };

            await _publishEndpoint.Publish(@event, cancellationToken);

            _logger.LogInformation(
                "Published InventoryAssetMaintainedV1 event. AssetId={AssetId}, Tag={Tag}, CorrelationId={CorrelationId}",
                assetId, assetTag, correlationId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to publish InventoryAssetMaintainedV1 event. AssetId={AssetId}, Tag={Tag}",
                assetId, assetTag);
            throw;
        }
    }
}
