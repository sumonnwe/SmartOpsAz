using Xunit;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Events;

namespace NotificationService.Tests.Domain;

/// <summary>
/// Unit tests for Notification aggregate root.
/// </summary>
public sealed class NotificationTests
{
    [Fact]
    public void CreateEmailNotification_WithValidData_CreatesNotification()
    {
        // Arrange & Act
        var notification = Notification.CreateEmailNotification(
            alertId: Guid.NewGuid(),
            alertTitle: "Device Offline",
            alertSeverity: 1,
            recipientEmail: "admin@hospital.local",
            subject: "[WARNING] Device Offline",
            body: "Device DEVICE-001 is offline");

        // Assert
        Assert.NotEqual(Guid.Empty, notification.Id);
        Assert.Equal(NotificationChannel.Email, notification.Channel);
        Assert.Equal(NotificationStatus.Pending, notification.Status);
        Assert.Equal("admin@hospital.local", notification.Recipient);
        Assert.Equal(0, notification.RetryCount);
    }

    [Fact]
    public void CreateTeamsNotification_WithValidData_CreatesNotification()
    {
        // Arrange & Act
        var notification = Notification.CreateTeamsNotification(
            alertId: Guid.NewGuid(),
            alertTitle: "High Temperature",
            alertSeverity: 2,
            webhookUrl: "https://teams.webhook.com/123",
            subject: "[CRITICAL] High Temperature",
            body: "Temperature exceeds threshold");

        // Assert
        Assert.NotEqual(Guid.Empty, notification.Id);
        Assert.Equal(NotificationChannel.Teams, notification.Channel);
        Assert.Equal(NotificationStatus.Pending, notification.Status);
        Assert.Equal("https://teams.webhook.com/123", notification.Recipient);
    }

    [Fact]
    public void CreateLogNotification_WithValidData_CreatesNotification()
    {
        // Arrange & Act
        var notification = Notification.CreateLogNotification(
            alertId: Guid.NewGuid(),
            alertTitle: "Test Alert",
            alertSeverity: 0,
            subject: "[INFO] Test Alert",
            body: "This is a test");

        // Assert
        Assert.NotEqual(Guid.Empty, notification.Id);
        Assert.Equal(NotificationChannel.Log, notification.Channel);
        Assert.Equal("APPLICATION_LOG", notification.Recipient);
    }

    [Fact]
    public void MarkAsSent_ChangesStatusToSent()
    {
        // Arrange
        var notification = Notification.CreateEmailNotification(
            alertId: Guid.NewGuid(),
            alertTitle: "Test",
            alertSeverity: 0,
            recipientEmail: "test@test.com",
            subject: "Test",
            body: "Test");

        // Act
        notification.MarkAsSent("external-msg-123");

        // Assert
        Assert.Equal(NotificationStatus.Sent, notification.Status);
        Assert.NotNull(notification.SentAtUtc);
        Assert.Equal("external-msg-123", notification.ExternalMessageId);
        Assert.Single(notification.Events);
        Assert.IsType<NotificationSentEvent>(notification.Events.First());
    }

    [Fact]
    public void MarkAsSent_OnAlreadySentNotification_ThrowsException()
    {
        // Arrange
        var notification = Notification.CreateEmailNotification(
            alertId: Guid.NewGuid(),
            alertTitle: "Test",
            alertSeverity: 0,
            recipientEmail: "test@test.com",
            subject: "Test",
            body: "Test");

        notification.MarkAsSent();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => notification.MarkAsSent());
    }

    [Fact]
    public void MarkAsFailed_IncrementsRetryCount()
    {
        // Arrange
        var notification = Notification.CreateEmailNotification(
            alertId: Guid.NewGuid(),
            alertTitle: "Test",
            alertSeverity: 0,
            recipientEmail: "test@test.com",
            subject: "Test",
            body: "Test");

        // Act
        notification.MarkAsFailed("Connection timeout");

        // Assert
        Assert.Equal(1, notification.RetryCount);
        Assert.Equal(NotificationStatus.Retrying, notification.Status);
        Assert.Equal("Connection timeout", notification.FailureReason);
    }

    [Fact]
    public void MarkAsFailed_ExceedsMaxRetries_MarksPermanentlyFailed()
    {
        // Arrange
        var notification = Notification.CreateEmailNotification(
            alertId: Guid.NewGuid(),
            alertTitle: "Test",
            alertSeverity: 0,
            recipientEmail: "test@test.com",
            subject: "Test",
            body: "Test");

        // Act
        notification.MarkAsFailed("Error 1", maxRetries: 3);
        notification.MarkAsFailed("Error 2", maxRetries: 3);
        notification.MarkAsFailed("Error 3", maxRetries: 3);

        // Assert
        Assert.Equal(3, notification.RetryCount);
        Assert.Equal(NotificationStatus.Failed, notification.Status);
    }

    [Fact]
    public void CreateEmailNotification_WithInvalidEmail_ThrowsException()
    {
        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            Notification.CreateEmailNotification(
                alertId: Guid.NewGuid(),
                alertTitle: "Test",
                alertSeverity: 0,
                recipientEmail: "",
                subject: "Test",
                body: "Test"));
    }
}