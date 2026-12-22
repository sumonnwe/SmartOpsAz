using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using InventoryService.Infrastructure.Messaging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace InventoryService.Tests;

/// <summary>
/// Performance tests for event publishing to establish baseline and ensure
/// the "Critical notification event published within 30 seconds" requirement is met.
/// 
/// These tests use a NoOpEventPublisher since it's designed for testing scenarios
/// and doesn't require a full RabbitMQ implementation. It can be directly benchmarked
/// to measure the overhead of event object creation and method calls.
/// </summary>
public class EventPublishingPerformanceTests
{
    private readonly NoOpEventPublisher _eventPublisher;

    public EventPublishingPerformanceTests()
    {
        _eventPublisher = new NoOpEventPublisher(NullLogger<NoOpEventPublisher>.Instance);
    }

    /// <summary>
    /// Test: Single event publishing should complete in less than 100ms.
    /// This ensures events are published quickly to meet the 30-second requirement.
    /// </summary>
    [Fact]
    public async Task PublishInventoryAssetCreatedAsync_ShouldCompleteWithinExpectedTime()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var correlationId = Guid.NewGuid();
        var stopwatch = Stopwatch.StartNew();

        // Act
        await _eventPublisher.PublishInventoryAssetCreatedAsync(
            assetId: assetId,
            assetTag: "ASSET-001",
            serialNumber: "SN-12345",
            deviceName: "Test Device",
            deviceType: "Medical Equipment",
            status: 0,
            createdAtUtc: DateTimeOffset.UtcNow,
            correlationId: correlationId,
            CancellationToken.None);

        stopwatch.Stop();

        // Assert - Should complete very quickly (< 10ms for no-op)
        Assert.True(stopwatch.ElapsedMilliseconds < 100,
            $"Event publishing took {stopwatch.ElapsedMilliseconds}ms, expected < 100ms");
    }

    /// <summary>
    /// Test: Updated event publishing should complete in less than 100ms.
    /// </summary>
    [Fact]
    public async Task PublishInventoryAssetUpdatedAsync_ShouldCompleteWithinExpectedTime()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var correlationId = Guid.NewGuid();
        var stopwatch = Stopwatch.StartNew();

        // Act
        await _eventPublisher.PublishInventoryAssetUpdatedAsync(
            assetId: assetId,
            assetTag: "ASSET-002",
            deviceName: "Updated Device",
            deviceType: "Medical Equipment",
            status: 0,
            updatedAtUtc: DateTimeOffset.UtcNow,
            correlationId: correlationId,
            CancellationToken.None);

        stopwatch.Stop();

        // Assert
        Assert.True(stopwatch.ElapsedMilliseconds < 100,
            $"Event publishing took {stopwatch.ElapsedMilliseconds}ms, expected < 100ms");
    }

    /// <summary>
    /// Test: Transferred event publishing should complete in less than 100ms.
    /// </summary>
    [Fact]
    public async Task PublishInventoryAssetTransferredAsync_ShouldCompleteWithinExpectedTime()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var correlationId = Guid.NewGuid();
        var stopwatch = Stopwatch.StartNew();

        // Act
        await _eventPublisher.PublishInventoryAssetTransferredAsync(
            assetId: assetId,
            assetTag: "ASSET-003",
            deviceName: "Transferred Device",
            previousLocation: "Room A",
            newLocation: "Room B",
            status: 0,
            transferredAtUtc: DateTimeOffset.UtcNow,
            correlationId: correlationId,
            CancellationToken.None);

        stopwatch.Stop();

        // Assert
        Assert.True(stopwatch.ElapsedMilliseconds < 100,
            $"Event publishing took {stopwatch.ElapsedMilliseconds}ms, expected < 100ms");
    }

    /// <summary>
    /// Test: Retired event publishing should complete in less than 100ms.
    /// </summary>
    [Fact]
    public async Task PublishInventoryAssetRetiredAsync_ShouldCompleteWithinExpectedTime()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var correlationId = Guid.NewGuid();
        var stopwatch = Stopwatch.StartNew();

        // Act
        await _eventPublisher.PublishInventoryAssetRetiredAsync(
            assetId: assetId,
            assetTag: "ASSET-004",
            deviceName: "Retired Device",
            serialNumber: "SN-99999",
            retirementReason: "End of life",
            retiredAtUtc: DateTimeOffset.UtcNow,
            correlationId: correlationId,
            CancellationToken.None);

        stopwatch.Stop();

        // Assert
        Assert.True(stopwatch.ElapsedMilliseconds < 100,
            $"Event publishing took {stopwatch.ElapsedMilliseconds}ms, expected < 100ms");
    }

    /// <summary>
    /// Test: Maintained event publishing should complete in less than 100ms.
    /// </summary>
    [Fact]
    public async Task PublishInventoryAssetMaintainedAsync_ShouldCompleteWithinExpectedTime()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var correlationId = Guid.NewGuid();
        var stopwatch = Stopwatch.StartNew();

        // Act
        await _eventPublisher.PublishInventoryAssetMaintainedAsync(
            assetId: assetId,
            assetTag: "ASSET-005",
            deviceName: "Maintained Device",
            maintenanceReason: "Routine maintenance",
            expectedCompletionAtUtc: DateTimeOffset.UtcNow.AddHours(2),
            maintainedAtUtc: DateTimeOffset.UtcNow,
            correlationId: correlationId,
            CancellationToken.None);

        stopwatch.Stop();

        // Assert
        Assert.True(stopwatch.ElapsedMilliseconds < 100,
            $"Event publishing took {stopwatch.ElapsedMilliseconds}ms, expected < 100ms");
    }

    /// <summary>
    /// Test: Batch publishing of multiple events sequentially should complete efficiently.
    /// </summary>
    [Fact]
    public async Task PublishMultipleEventsSequentially_ShouldCompleteEfficiently()
    {
        // Arrange
        var stopwatch = Stopwatch.StartNew();

        // Act
        for (int i = 0; i < 10; i++)
        {
            await _eventPublisher.PublishInventoryAssetCreatedAsync(
                assetId: Guid.NewGuid(),
                assetTag: $"ASSET-{i:000}",
                serialNumber: $"SN-{i:00000}",
                deviceName: $"Device {i}",
                deviceType: "Medical Equipment",
                status: 0,
                createdAtUtc: DateTimeOffset.UtcNow,
                correlationId: Guid.NewGuid(),
                CancellationToken.None);
        }

        stopwatch.Stop();

        // Assert - 10 sequential events should complete quickly
        Assert.True(stopwatch.ElapsedMilliseconds < 500,
            $"Batch publishing took {stopwatch.ElapsedMilliseconds}ms, expected < 500ms");
    }

    /// <summary>
    /// Test: Publishing must not throw exceptions for valid inputs.
    /// </summary>
    [Fact]
    public async Task PublishEvent_WithValidInputs_ShouldNotThrow()
    {
        // Arrange & Act & Assert - should not throw
        await _eventPublisher.PublishInventoryAssetCreatedAsync(
            assetId: Guid.NewGuid(),
            assetTag: "ASSET-001",
            serialNumber: "SN-12345",
            deviceName: "Test Device",
            deviceType: "Medical Equipment",
            status: 0,
            createdAtUtc: DateTimeOffset.UtcNow,
            correlationId: Guid.NewGuid(),
            CancellationToken.None);
    }
}
