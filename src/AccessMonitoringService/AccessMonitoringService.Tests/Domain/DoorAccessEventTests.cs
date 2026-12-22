using Xunit;
using AccessMonitoringService.Domain.Entities;
using AccessMonitoringService.Domain.Enums;

namespace AccessMonitoringService.Tests.Domain;

public class DoorAccessEventTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateEventWithCorrectProperties()
    {
        // Arrange
        var eventId = Guid.NewGuid();
        var externalEventId = Guid.NewGuid().ToString();
        var doorId = Guid.NewGuid();
        var eventType = DoorEventType.DoorOpened;
        var cardNumberMasked = "****5678";
        var occurredAt = DateTimeOffset.UtcNow;
        var correlationId = Guid.NewGuid();

        // Act
        var @event = DoorAccessEvent.Create(
            eventId, externalEventId, doorId, eventType,
            cardNumberMasked, null, null, occurredAt, correlationId);

        // Assert
        Assert.NotNull(@event);
        Assert.Equal(eventId, @event.Id);
        Assert.Equal(externalEventId, @event.ExternalEventId);
        Assert.Equal(doorId, @event.DoorId);
        Assert.Equal(eventType, @event.EventType);
        Assert.Equal(cardNumberMasked, @event.CardNumberMasked);
    }

    [Fact]
    public void Create_WithUnauthorizedAccess_ShouldRaiseSecurityEvent()
    {
        // Arrange
        var eventType = DoorEventType.UnauthorizedAccess;

        // Act
        var @event = DoorAccessEvent.Create(
            Guid.NewGuid(),
            Guid.NewGuid().ToString(),
            Guid.NewGuid(),
            eventType,
            "****9999",
            "Unknown",
            null,
            DateTimeOffset.UtcNow,
            Guid.NewGuid());

        // Assert
        Assert.NotEmpty(@event.DomainEvents);
        Assert.Contains(
            @event.DomainEvents,
            e => e.GetType().Name == "SecurityIncidentDetectedEvent");
    }

    [Fact]
    public void Create_WithForcedOpen_ShouldRaiseSecurityEvent()
    {
        // Arrange
        var eventType = DoorEventType.ForcedOpen;

        // Act
        var @event = DoorAccessEvent.Create(
            Guid.NewGuid(),
            Guid.NewGuid().ToString(),
            Guid.NewGuid(),
            eventType,
            null,
            null,
            null,
            DateTimeOffset.UtcNow,
            Guid.NewGuid());

        // Assert
        Assert.NotEmpty(@event.DomainEvents);
    }

    [Fact]
    public void IsAuthorized_ShouldReturnTrueForNormalAccess()
    {
        // Arrange
        var @event = DoorAccessEvent.Create(
            Guid.NewGuid(),
            Guid.NewGuid().ToString(),
            Guid.NewGuid(),
            DoorEventType.CardAccessGranted,
            "****5678",
            "Employee001",
            null,
            DateTimeOffset.UtcNow,
            Guid.NewGuid());

        // Act
        var isAuthorized = @event.IsAuthorized;

        // Assert
        Assert.True(isAuthorized);
    }

    [Fact]
    public void IsAuthorized_ShouldReturnFalseForSecurityEvent()
    {
        // Arrange
        var @event = DoorAccessEvent.Create(
            Guid.NewGuid(),
            Guid.NewGuid().ToString(),
            Guid.NewGuid(),
            DoorEventType.UnauthorizedAccess,
            null,
            null,
            null,
            DateTimeOffset.UtcNow,
            Guid.NewGuid());

        // Act
        var isAuthorized = @event.IsAuthorized;

        // Assert
        Assert.False(isAuthorized);
    }
}

public class DoorTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateDoorWithCorrectProperties()
    {
        // Arrange
        var doorId = Guid.NewGuid();
        var doorName = "ICU Entry Door";
        var location = "ICU Ward A";
        var securityLevel = "High";

        // Act
        var door = Door.Create(doorId, doorName, location, null, securityLevel);

        // Assert
        Assert.NotNull(door);
        Assert.Equal(doorId, door.Id);
        Assert.Equal(doorName, door.DoorName);
        Assert.Equal(location, door.Location);
        Assert.Equal(securityLevel, door.SecurityLevel);
    }

    [Fact]
    public void UpdateStatus_WithValidStatus_ShouldUpdateDoorStatus()
    {
        // Arrange
        var door = Door.Create(Guid.NewGuid(), "Test Door", "Location A", null, "Medium");
        var newStatus = "Closed";

        // Act
        door.UpdateStatus(newStatus);

        // Assert
        Assert.Equal(newStatus, door.CurrentStatus);
    }

    [Fact]
    public void LogEvent_WithValidEvent_ShouldRecordAccessLog()
    {
        // Arrange
        var door = Door.Create(Guid.NewGuid(), "Test Door", "Location A", null, "Medium");
        var accessEvent = DoorAccessEvent.Create(
            Guid.NewGuid(),
            Guid.NewGuid().ToString(),
            door.Id,
            DoorEventType.DoorOpened,
            "****5678",
            "Employee001",
            null,
            DateTimeOffset.UtcNow,
            Guid.NewGuid());

        // Act
        door.LogEvent(accessEvent);

        // Assert
        Assert.NotEmpty(door.AccessLogs);
        Assert.Contains(door.AccessLogs, log => log.EventId == accessEvent.Id);
    }

    [Fact]
    public void GetRecentEvents_ShouldReturnEventsFromLast24Hours()
    {
        // Arrange
        var door = Door.Create(Guid.NewGuid(), "Test Door", "Location A", null, "Medium");

        // Add recent event
        var recentEvent = DoorAccessEvent.Create(
            Guid.NewGuid(),
            Guid.NewGuid().ToString(),
            door.Id,
            DoorEventType.DoorOpened,
            "****5678",
            "Employee001",
            null,
            DateTimeOffset.UtcNow.AddHours(-1),
            Guid.NewGuid());

        door.LogEvent(recentEvent);

        // Act
        var recentEvents = door.GetRecentEvents(TimeSpan.FromHours(24));

        // Assert
        Assert.NotEmpty(recentEvents);
        Assert.Contains(recentEvents, e => e.EventId == recentEvent.Id);
    }
}
