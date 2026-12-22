using Xunit;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;

namespace NotificationService.Tests.Domain;

public class NotificationDeliveryTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateDeliveryWithPendingStatus()
    {
        // Arrange
        var deliveryId = Guid.NewGuid();
        var alertId = Guid.NewGuid();
        var channel = NotificationChannel.Email;
        var recipient = "admin@hospital.com";
        var subject = "Critical Alert";
        var message = "Critical temperature alert raised";

        // Act
        var delivery = NotificationDelivery.Create(
            deliveryId, alertId, channel, recipient, subject, message, Guid.NewGuid());

        // Assert
        Assert.NotNull(delivery);
        Assert.Equal(deliveryId, delivery.Id);
        Assert.Equal(alertId, delivery.AlertId);
        Assert.Equal(channel, delivery.Channel);
        Assert.Equal(recipient, delivery.Recipient);
        Assert.Equal(NotificationStatus.Pending, delivery.Status);
        Assert.Equal(0, delivery.AttemptCount);
    }

    [Fact]
    public void Send_WithSuccess_ShouldUpdateStatusToSent()
    {
        // Arrange
        var delivery = NotificationDeliveryTestFixture.CreatePendingDelivery();

        // Act
        delivery.MarkAsSent();

        // Assert
        Assert.Equal(NotificationStatus.Sent, delivery.Status);
        Assert.NotNull(delivery.SentAtUtc);
    }

    [Fact]
    public void RetryDelivery_WithFailure_ShouldIncrementAttemptCount()
    {
        // Arrange
        var delivery = NotificationDeliveryTestFixture.CreatePendingDelivery();
        var failureReason = "SMTP connection timeout";

        // Act
        delivery.RecordFailure(failureReason);

        // Assert
        Assert.Equal(1, delivery.AttemptCount);
        Assert.Equal(failureReason, delivery.FailureReason);
        Assert.NotNull(delivery.LastAttemptAtUtc);
    }

    [Fact]
    public void RecordFailure_MultipleAttempts_ShouldTrackAttemptCount()
    {
        // Arrange
        var delivery = NotificationDeliveryTestFixture.CreatePendingDelivery();

        // Act
        delivery.RecordFailure("Attempt 1 failed");
        delivery.RecordFailure("Attempt 2 failed");
        delivery.RecordFailure("Attempt 3 failed");

        // Assert
        Assert.Equal(3, delivery.AttemptCount);
    }

    [Fact]
    public void CanRetry_AfterMaxAttempts_ShouldReturnFalse()
    {
        // Arrange
        var delivery = NotificationDeliveryTestFixture.CreatePendingDelivery();
        const int maxRetries = 3;

        // Act
        for (int i = 0; i < maxRetries; i++)
        {
            delivery.RecordFailure($"Attempt {i + 1} failed");
        }

        var canRetry = delivery.CanRetry(maxRetries);

        // Assert
        Assert.False(canRetry);
    }

    [Fact]
    public void MarkAsDeadLettered_WithReason_ShouldUpdateStatus()
    {
        // Arrange
        var delivery = NotificationDeliveryTestFixture.CreatePendingDelivery();
        var reason = "Max retries exceeded";

        // Act
        delivery.MarkAsDeadLettered(reason);

        // Assert
        Assert.Equal(NotificationStatus.Failed, delivery.Status);
        Assert.Equal(reason, delivery.FailureReason);
    }
}

public class NotificationDeliveryTestFixture
{
    public static NotificationDelivery CreatePendingDelivery()
    {
        return NotificationDelivery.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            NotificationChannel.Email,
            "test@hospital.com",
            "Test Alert",
            "This is a test notification",
            Guid.NewGuid());
    }

    public static NotificationDelivery CreateSentDelivery()
    {
        var delivery = CreatePendingDelivery();
        delivery.MarkAsSent();
        return delivery;
    }

    public static NotificationDelivery CreateFailedDelivery()
    {
        var delivery = CreatePendingDelivery();
        delivery.RecordFailure("SMTP error");
        delivery.RecordFailure("SMTP error - retry 1");
        delivery.RecordFailure("SMTP error - retry 2");
        delivery.MarkAsDeadLettered("Max retries exceeded");
        return delivery;
    }
}
