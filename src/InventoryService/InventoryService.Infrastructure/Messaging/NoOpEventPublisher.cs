using InventoryService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace InventoryService.Infrastructure.Messaging;

/// <summary>
/// No-operation event publisher for testing and development.
/// Used when RabbitMQ is disabled.
/// Logs events but does not publish them.
/// </summary>
public sealed class NoOpEventPublisher : IEventPublisher
{
    private readonly ILogger<NoOpEventPublisher> _logger;

    public NoOpEventPublisher(ILogger<NoOpEventPublisher> logger)
    {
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
        _logger.LogInformation(
            "[NoOp] Would publish InventoryAssetCreatedV1: AssetId={AssetId}, Tag={Tag}, SerialNumber={SerialNumber}, DeviceName={DeviceName}, Status={Status}, CorrelationId={CorrelationId}",
            assetId, assetTag, serialNumber, deviceName, status, correlationId);

        await Task.CompletedTask;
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
        _logger.LogInformation(
            "[NoOp] Would publish InventoryAssetUpdatedV1: AssetId={AssetId}, Tag={Tag}, DeviceName={DeviceName}, Status={Status}, CorrelationId={CorrelationId}",
            assetId, assetTag, deviceName, status, correlationId);

        await Task.CompletedTask;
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
        _logger.LogInformation(
            "[NoOp] Would publish InventoryAssetTransferredV1: AssetId={AssetId}, Tag={Tag}, DeviceName={DeviceName}, From={PreviousLocation}, To={NewLocation}, CorrelationId={CorrelationId}",
            assetId, assetTag, deviceName, previousLocation, newLocation, correlationId);

        await Task.CompletedTask;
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
        _logger.LogInformation(
            "[NoOp] Would publish InventoryAssetRetiredV1: AssetId={AssetId}, Tag={Tag}, SerialNumber={SerialNumber}, DeviceName={DeviceName}, Reason={Reason}, CorrelationId={CorrelationId}",
            assetId, assetTag, serialNumber, deviceName, retirementReason, correlationId);

        await Task.CompletedTask;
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
        _logger.LogInformation(
            "[NoOp] Would publish InventoryAssetMaintainedV1: AssetId={AssetId}, Tag={Tag}, DeviceName={DeviceName}, Reason={Reason}, ExpectedCompletion={ExpectedCompletion}, CorrelationId={CorrelationId}",
            assetId, assetTag, deviceName, maintenanceReason, expectedCompletionAtUtc, correlationId);

        await Task.CompletedTask;
    }
}
