using Xunit;
using EnvironmentService.Domain.Entities;
using EnvironmentService.Domain.Enums;
using EnvironmentService.Domain.Events;

namespace EnvironmentService.Tests.Domain;

/// <summary>
/// Unit tests for TemperatureSensor aggregate root.
/// </summary>
public sealed class TemperatureSensorTests
{
    [Fact]
    public void Register_WithValidData_CreatesActiveSensor()
    {
        // Arrange & Act
        var sensor = TemperatureSensor.Register(
            sensorCode: "TEMP-001",
            sensorName: "ICU Temperature Sensor",
            location: "ICU Room 101",
            minimumThreshold: 18m,
            maximumThreshold: 24m);

        // Assert
        Assert.NotEqual(Guid.Empty, sensor.Id);
        Assert.Equal("TEMP-001", sensor.SensorCode);
        Assert.Equal("ICU Temperature Sensor", sensor.SensorName);
        Assert.Equal("ICU Room 101", sensor.Location);
        Assert.Equal(18m, sensor.MinimumThreshold);
        Assert.Equal(24m, sensor.MaximumThreshold);
        Assert.Equal(SensorStatus.Active, sensor.Status);
        Assert.False(sensor.IsDeleted);
    }

    [Fact]
    public void Register_WithInvalidThresholds_ThrowsException()
    {
        // Arrange, Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            TemperatureSensor.Register(
                sensorCode: "TEMP-001",
                sensorName: "Test Sensor",
                location: "Test Location",
                minimumThreshold: 24m,
                maximumThreshold: 18m)); // Min >= Max
    }

    [Fact]
    public void RecordReading_WithNormalTemperature_DoesNotPublishAlert()
    {
        // Arrange
        var sensor = TemperatureSensor.Register(
            sensorCode: "TEMP-001",
            sensorName: "Test Sensor",
            location: "Test Location",
            minimumThreshold: 18m,
            maximumThreshold: 24m);

        // Act
        sensor.RecordReading(20m, DateTimeOffset.UtcNow);

        // Assert
        Assert.Equal(20m, sensor.CurrentTemperature);
        Assert.Empty(sensor.Events); // No alert published
    }

    [Fact]
    public void RecordReading_WithHighTemperature_PublishesAlert()
    {
        // Arrange
        var sensor = TemperatureSensor.Register(
            sensorCode: "TEMP-001",
            sensorName: "Test Sensor",
            location: "Test Location",
            minimumThreshold: 18m,
            maximumThreshold: 24m);

        // Act
        sensor.RecordReading(30m, DateTimeOffset.UtcNow);

        // Assert
        Assert.Equal(30m, sensor.CurrentTemperature);
        Assert.Single(sensor.Events);
        Assert.IsType<TemperatureAlertRaisedEvent>(sensor.Events.First());
    }

    [Fact]
    public void RecordReading_WithLowTemperature_PublishesAlert()
    {
        // Arrange
        var sensor = TemperatureSensor.Register(
            sensorCode: "TEMP-001",
            sensorName: "Test Sensor",
            location: "Test Location",
            minimumThreshold: 18m,
            maximumThreshold: 24m);

        // Act
        sensor.RecordReading(10m, DateTimeOffset.UtcNow);

        // Assert
        Assert.Equal(10m, sensor.CurrentTemperature);
        Assert.Single(sensor.Events);
    }

    [Fact]
    public void RecordReading_DuplicateAlertSuppression_WithinTimeWindow()
    {
        // Arrange
        var sensor = TemperatureSensor.Register(
            sensorCode: "TEMP-001",
            sensorName: "Test Sensor",
            location: "Test Location",
            minimumThreshold: 18m,
            maximumThreshold: 24m);

        var now = DateTimeOffset.UtcNow;

        // Act - Record abnormal temperature
        sensor.RecordReading(30m, now);
        Assert.Single(sensor.Events); // First alert published

        sensor.ClearEvents();

        // Record same abnormal temperature again (within 60 seconds)
        sensor.RecordReading(30m, now.AddSeconds(30));

        // Assert - No duplicate alert published
        Assert.Empty(sensor.Events);
    }

    [Fact]
    public void RecordReading_DuplicateAlertSuppression_AfterTimeWindow()
    {
        // Arrange
        var sensor = TemperatureSensor.Register(
            sensorCode: "TEMP-001",
            sensorName: "Test Sensor",
            location: "Test Location",
            minimumThreshold: 18m,
            maximumThreshold: 24m);

        var now = DateTimeOffset.UtcNow;

        // Act - Record abnormal temperature
        sensor.RecordReading(30m, now);
        sensor.ClearEvents();

        // Record after 60+ seconds
        sensor.RecordReading(30m, now.AddSeconds(65));

        // Assert - Alert is published again
        Assert.Single(sensor.Events);
    }

    [Fact]
    public void UpdateThresholds_WithValidValues_UpdatesThresholds()
    {
        // Arrange
        var sensor = TemperatureSensor.Register(
            sensorCode: "TEMP-001",
            sensorName: "Test Sensor",
            location: "Test Location",
            minimumThreshold: 18m,
            maximumThreshold: 24m);

        // Act
        sensor.UpdateThresholds(16m, 26m);

        // Assert
        Assert.Equal(16m, sensor.MinimumThreshold);
        Assert.Equal(26m, sensor.MaximumThreshold);
    }

    [Fact]
    public void Deactivate_SetsSensorToInactive()
    {
        // Arrange
        var sensor = TemperatureSensor.Register(
            sensorCode: "TEMP-001",
            sensorName: "Test Sensor",
            location: "Test Location",
            minimumThreshold: 18m,
            maximumThreshold: 24m);

        // Act
        sensor.Deactivate();

        // Assert
        Assert.Equal(SensorStatus.Inactive, sensor.Status);
    }

    [Fact]
    public void Delete_SoftDeletesSensor()
    {
        // Arrange
        var sensor = TemperatureSensor.Register(
            sensorCode: "TEMP-001",
            sensorName: "Test Sensor",
            location: "Test Location",
            minimumThreshold: 18m,
            maximumThreshold: 24m);

        // Act
        sensor.Delete();

        // Assert
        Assert.True(sensor.IsDeleted);
        Assert.Equal(SensorStatus.Inactive, sensor.Status);
    }

    [Fact]
    public void RecordReading_OnDeletedSensor_ThrowsException()
    {
        // Arrange
        var sensor = TemperatureSensor.Register(
            sensorCode: "TEMP-001",
            sensorName: "Test Sensor",
            location: "Test Location",
            minimumThreshold: 18m,
            maximumThreshold: 24m);

        sensor.Delete();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            sensor.RecordReading(20m, DateTimeOffset.UtcNow));
    }
}