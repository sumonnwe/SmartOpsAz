namespace InventoryService.Application.Interfaces;

/// <summary>
/// Interface for publishing inventory-related integration events.
/// Used to notify other microservices about inventory asset state changes.
/// </summary>
public interface IEventPublisher
{
    /// <summary>
    /// Publish an inventory asset created event.
    /// </summary>
    Task PublishInventoryAssetCreatedAsync(
        Guid assetId,
        string assetTag,
        string serialNumber,
        string deviceName,
        string? deviceType,
        int status,
        DateTimeOffset createdAtUtc,
        Guid correlationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Publish an inventory asset updated event.
    /// </summary>
    Task PublishInventoryAssetUpdatedAsync(
        Guid assetId,
        string assetTag,
        string deviceName,
        string? deviceType,
        int status,
        DateTimeOffset updatedAtUtc,
        Guid correlationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Publish an inventory asset transferred event.
    /// </summary>
    Task PublishInventoryAssetTransferredAsync(
        Guid assetId,
        string assetTag,
        string deviceName,
        string? previousLocation,
        string? newLocation,
        int status,
        DateTimeOffset transferredAtUtc,
        Guid correlationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Publish an inventory asset retired event.
    /// </summary>
    Task PublishInventoryAssetRetiredAsync(
        Guid assetId,
        string assetTag,
        string deviceName,
        string serialNumber,
        string? retirementReason,
        DateTimeOffset retiredAtUtc,
        Guid correlationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Publish an inventory asset maintenance event.
    /// </summary>
    Task PublishInventoryAssetMaintainedAsync(
        Guid assetId,
        string assetTag,
        string deviceName,
        string? maintenanceReason,
        DateTimeOffset? expectedCompletionAtUtc,
        DateTimeOffset maintainedAtUtc,
        Guid correlationId,
        CancellationToken cancellationToken = default);
}
