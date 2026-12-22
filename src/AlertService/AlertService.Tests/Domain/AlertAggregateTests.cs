using Xunit;
using AlertService.Domain.Entities;
using AlertService.Domain.Enums;
using AlertService.Domain.Events;

namespace AlertService.Tests.Domain;

public class AlertAggregateTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateAlertWithOpenStatus()
    {
        // Arrange
        var alertId = Guid.NewGuid();
        var alertCode = "TEMP-CRITICAL-001";
        var sourceType = AlertSource.TemperatureThreshold;
        var sourceId = Guid.NewGuid();
        var severity = AlertSeverity.Critical;
        var title = "Critical Temperature Alert";
        var description = "Temperature exceeded critical threshold";
        var locationId = Guid.NewGuid();
        var correlationId = Guid.NewGuid();
        var deduplicationKey = $"{sourceType}-{sourceId}";

        // Act
        var alert = Alert.FromTemperatureAlert(
            sourceId,                // sensorId
            alertCode,               // sensorCode
            "Test Location",         // location
            100.0m,                  // temperature (example value)
            0.0m,                    // minThreshold (example value)
            200.0m,                  // maxThreshold (example value)
            correlationId.ToString() // sourceEventId
        );

        // Assert
        Assert.NotNull(alert);
        Assert.Equal(alertId, alert.Id);
        Assert.Equal(alertCode, alert.RelatedSensorId.ToString());
        Assert.Equal(severity, alert.Severity);
        Assert.Equal(AlertStatus.Active, alert.Status);
        Assert.Equal(title, alert.Title);
        Assert.Equal(locationId, alert.SourceEventId);
        //Assert.Equal(0, alert.Escalate);
        Assert.NotEmpty(alert.Events);
    }

    [Fact]
    public void Acknowledge_WithValidUser_ShouldChangeStatusToAcknowledged()
    {
        // Arrange
        var alert = AlertTestFixture.CreateOpenAlert();
        var userId = Guid.NewGuid();

        // Act
        alert.Acknowledge(userId.ToString());

        // Assert
        Assert.Equal(AlertStatus.Acknowledged, alert.Status);
        Assert.NotNull(alert.AcknowledgedAtUtc);
        Assert.Equal(userId.ToString(), alert.AcknowledgedByUserId);
    }

    [Fact]
    public void Acknowledge_OnResolvedAlert_ShouldThrowException()
    {
        // Arrange
        var alert = AlertTestFixture.CreateResolvedAlert();
        var userId = Guid.NewGuid();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => alert.Acknowledge(userId.ToString()));
    }

    [Fact]
    public void Resolve_WithValidNoteAndUser_ShouldChangeStatusToResolved()
    {
        // Arrange
        var alert = AlertTestFixture.CreateAcknowledgedAlert();
        var userId = Guid.NewGuid();
        var resolutionNote = "Issue resolved - device restarted";

        // Act
        alert.Resolve(userId.ToString(), resolutionNote);

        // Assert
        Assert.Equal(AlertStatus.Resolved, alert.Status);
        Assert.NotNull(alert.ResolvedAtUtc);
        Assert.Equal(userId.ToString(), alert.ResolvedByUserId);
        Assert.Equal(resolutionNote, alert.ResolutionNotes);
    }

    [Fact]
    public void Resolve_WithoutResolutionNote_ShouldThrowException()
    {
        // Arrange
        var alert = AlertTestFixture.CreateAcknowledgedAlert();
        var userId = Guid.NewGuid();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => alert.Resolve(userId.ToString(), string.Empty));
    }

    [Fact]
    public void Resolve_OnResolvedAlert_ShouldThrowException()
    {
        // Arrange
        var alert = AlertTestFixture.CreateResolvedAlert();
        var userId = Guid.NewGuid();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => alert.Resolve(userId.ToString(), "note"));
    }

    [Fact]
    public void Reopen_OnResolvedAlert_ShouldChangeStatusToReopened()
    {
        // Arrange
        var alert = AlertTestFixture.CreateResolvedAlert();
        var userId = Guid.NewGuid();
        var reason = "Issue recurred";

        // Act
        alert.Reopen(userId.ToString(), reason);

        // Assert
        Assert.Equal(AlertStatus.Reopened, alert.Status);
        Assert.Null(alert.ResolvedAtUtc);
        Assert.Null(alert.ResolvedByUserId);
    }

    [Fact]
    public void Reopen_OnOpenAlert_ShouldThrowException()
    {
        // Arrange
        var alert = AlertTestFixture.CreateOpenAlert();
        var userId = Guid.NewGuid();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => alert.Reopen(userId.ToString(), "reason"));
    }

    [Fact]
    public void Escalate_OnOpenAlert_ShouldIncrementEscalationLevel()
    {
        // Arrange
        var alert = AlertTestFixture.CreateOpenAlert();
        var initialLevel = 0; // Assuming escalation starts at 0, adjust if needed

        // Act
        alert.Escalate(initialLevel + 1, "Test escalation");

        // Assert
        Assert.Equal(initialLevel + 1, alert.EscalationLevel);
        Assert.NotEmpty(alert.Events);
    }

    [Fact]
    public void Escalate_OnResolvedAlert_ShouldThrowException()
    {
        // Arrange
        var alert = AlertTestFixture.CreateResolvedAlert();
        var escalationLevel = 1; // Assuming escalation starts at 0, adjust if needed

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => alert.Escalate(escalationLevel, "Test escalation"));
    }

    [Fact]
    public void AlertHistoryRecordsAllStatusTransitions()
    {
        // Arrange & Act
        var alert = Alert.FromTemperatureAlert(
            Guid.NewGuid(),                // sensorId
            "TEST-001",                    // sensorCode
            "Test Location",               // location
            70.0m,                         // temperature
            60.0m,                         // minThreshold
            80.0m,                         // maxThreshold
            Guid.NewGuid().ToString()      // sourceEventId
        );

        var userId = Guid.NewGuid().ToString();
        alert.Acknowledge(userId);
        alert.Resolve(userId, "Resolved");

        // Assert
        Assert.NotEmpty(alert.Events);
        Assert.Contains(alert.Events, e => e is AlertCreatedEvent);
        Assert.Contains(alert.Events, e => e is AlertAcknowledgedEvent);
        Assert.Contains(alert.Events, e => e is AlertResolvedEvent);
    }
}

/// <summary>
/// Test fixture providing common test data for Alert tests.
/// </summary>
public static class AlertTestFixture
{
    public static Alert CreateOpenAlert()
    {
        return Alert.FromTemperatureAlert(
            Guid.NewGuid(),                // sensorId
            "TEST-ALERT-001",              // sensorCode
            "Test Location",               // location
            75.0m,                         // temperature
            60.0m,                         // minThreshold
            80.0m,                         // maxThreshold
            Guid.NewGuid().ToString()      // sourceEventId
        );
    }

    public static Alert CreateAcknowledgedAlert()
    {
        var alert = CreateOpenAlert();
        alert.Acknowledge(Guid.NewGuid().ToString());
        alert.ClearEvents();
        return alert;
    }

    public static Alert CreateResolvedAlert()
    {
        var alert = CreateAcknowledgedAlert();
        alert.Resolve(Guid.NewGuid().ToString(), "Resolved for testing");
        alert.ClearEvents();
        return alert;
    }
}
