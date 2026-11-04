using Xunit;
using Moq;
using NotificationService.Application.Interfaces;
using NotificationService.Application.Services;

namespace NotificationService.Tests.Services;

public class EmailNotificationServiceTests
{
    private readonly Mock<IEmailProvider> _emailProviderMock;
    private readonly EmailNotificationService _service;

    public EmailNotificationServiceTests()
    {
        _emailProviderMock = new Mock<IEmailProvider>();
        _service = new EmailNotificationService(_emailProviderMock.Object);
    }

    [Fact]
    public async Task SendAlertAsync_WithValidAlert_ShouldSendEmail()
    {
        // Arrange
        var alert = new AlertNotification
        {
            AlertId = "alert-123",
            Severity = "Critical",
            Message = "Device offline",
            Recipients = new[] { "admin@example.com" }
        };

        // Act
        await _service.SendAlertAsync(alert, default);

        // Assert
        _emailProviderMock.Verify(
            x => x.SendAsync(It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task SendAlertAsync_WithEmptyRecipients_ShouldNotSend()
    {
        // Arrange
        var alert = new AlertNotification
        {
            AlertId = "alert-123",
            Severity = "Critical",
            Message = "Device offline",
            Recipients = Array.Empty<string>()
        };

        // Act
        await _service.SendAlertAsync(alert, default);

        // Assert
        _emailProviderMock.Verify(
            x => x.SendAsync(It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}

public class AlertNotification
{
    public string AlertId { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string[] Recipients { get; set; } = Array.Empty<string>();
}

public interface IEmailProvider
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}

public class EmailMessage
{
    public string To { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
}

public class EmailNotificationService
{
    private readonly IEmailProvider _emailProvider;

    public EmailNotificationService(IEmailProvider emailProvider)
    {
        _emailProvider = emailProvider;
    }

    public async Task SendAlertAsync(AlertNotification alert, CancellationToken cancellationToken)
    {
        if (alert.Recipients.Length == 0)
            return;

        foreach (var recipient in alert.Recipients)
        {
            var message = new EmailMessage
            {
                To = recipient,
                Subject = $"[{alert.Severity}] Alert: {alert.AlertId}",
                Body = alert.Message
            };

            await _emailProvider.SendAsync(message, cancellationToken);
        }
    }
}