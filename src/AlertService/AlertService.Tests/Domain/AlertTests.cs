using Xunit;
using AlertService.Domain.Entities;
using AlertService.Domain.Enums;
using AlertService.Domain.Events;

namespace AlertService.Tests.Domain;

/// <summary>
/// Unit tests for Alert aggregate root.
/// </summary>
public sealed class AlertTests
{
    [Fact]
    public void FromDeviceOffline_CreatesAlertWithWarningSeverity()
    {
        // Arrange & Act
        var alert = Alert.FromDeviceOffline(
            deviceId: Guid.NewGuid(),
            deviceCode: "DEVICE-001",
            sourceEventId: Guid.NewGuid().ToString());

        // Assert
        Assert.NotEqual(Guid.Empty, alert.Id);
        Assert.Equal(AlertSource.DeviceOffline, alert.Source);
        Assert.Equal(AlertSeverity.Warning, alert.Severity);
        Assert.Equal(AlertStatus.Active, alert.Status);
        Assert.Single(alert.Events);
        Assert.IsType<AlertCreatedEvent>(alert.Events.First());
    }

    [Fact]
    public void FromTemperatureAlert_HighTemp_CreatesCriticalAlert()
    {
        // Arrange & Act
        var alert = Alert.FromTemperatureAlert(
            sensorId: Guid.NewGuid(),
            sensorCode: "TEMP-001",
            location: "ICU Room 101",
            temperature: 35m,
            minThreshold: 18m,
            maxThreshold: 24m,
            sourceEventId: Guid.NewGuid().ToString());

        // Assert
        Assert.Equal(AlertSource.TemperatureThreshold, alert.Source);
        Assert.Equal(AlertSeverity.Critical, alert.Severity); // Deviation > 10
        Assert.Equal(AlertStatus.Active, alert.Status);
    }

    [Fact]
    public void FromTemperatureAlert_LowTemp_CreatesWarningAlert()
    {
        // Arrange & Act
        var alert = Alert.FromTemperatureAlert(
            sensorId: Guid.NewGuid(),
            sensorCode: "TEMP-001",
            location: "ICU Room 101",
            temperature: 16m,
            minThreshold: 18m,
            maxThreshold: 24m,
            sourceEventId: Guid.NewGuid().ToString());

        // Assert
        Assert.Equal(AlertSeverity.Warning, alert.Severity); // Small deviation
        Assert.Contains("Low Temperature", alert.Title);
    }

    [Fact]
    public void Acknowledge_ChangesStatusToAcknowledged()
    {
        // Arrange
        var alert = Alert.FromDeviceOffline(
            deviceId: Guid.NewGuid(),
            deviceCode: "DEVICE-001",
            sourceEventId: Guid.NewGuid().ToString());

        alert.ClearEvents();

        // Act
        alert.Acknowledge("user-123");

        // Assert
        Assert.Equal(AlertStatus.Acknowledged, alert.Status);
        Assert.NotNull(alert.AcknowledgedAtUtc);
        Assert.Equal("user-123", alert.AcknowledgedByUserId);
        Assert.Single(alert.Events);
        Assert.IsType<AlertAcknowledgedEvent>(alert.Events.First());
    }

    [Fact]
    public void Acknowledge_OnNonActiveAlert_ThrowsException()
    {
        // Arrange
        var alert = Alert.FromDeviceOffline(
            deviceId: Guid.NewGuid(),
            deviceCode: "DEVICE-001",
            sourceEventId: Guid.NewGuid().ToString());

        alert.Acknowledge("user-123");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => alert.Acknowledge("user-456"));
    }

    [Fact]
    public void Resolve_ChangesStatusToResolved()
    {
        // Arrange
        var alert = Alert.FromDeviceOffline(
            deviceId: Guid.NewGuid(),
            deviceCode: "DEVICE-001",
            sourceEventId: Guid.NewGuid().ToString());

        alert.ClearEvents();

        // Act
        alert.Resolve("user-123", "Device came back online");

        // Assert
        Assert.Equal(AlertStatus.Resolved, alert.Status);
        Assert.NotNull(alert.ResolvedAtUtc);
        Assert.Equal("user-123", alert.ResolvedByUserId);
        Assert.Equal("Device came back online", alert.ResolutionNotes);
        Assert.Single(alert.Events);
        Assert.IsType<AlertResolvedEvent>(alert.Events.First());
    }

    [Fact]
    public void Resolve_OnAlreadyResolved_ThrowsException()
    {
        // Arrange
        var alert = Alert.FromDeviceOffline(
            deviceId: Guid.NewGuid(),
            deviceCode: "DEVICE-001",
            sourceEventId: Guid.NewGuid().ToString());

        alert.Resolve("user-123");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => alert.Resolve("user-456"));
    }
}