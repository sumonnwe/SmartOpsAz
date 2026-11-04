using MediatR;
using NotificationService.Application.Interfaces;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration; 

namespace NotificationService.Application.UseCases;

/// <summary>
/// Command handler for processing an alert and creating notifications.
/// Creates notifications for each delivery channel.
/// </summary>
public sealed class ProcessAlertNotificationHandler : IRequestHandler<ProcessAlertNotificationCommand>
{
    private readonly INotificationRepository _repository;
    private readonly ILogger<ProcessAlertNotificationHandler> _logger;
    private readonly IConfiguration _configuration;

    public ProcessAlertNotificationHandler(
        INotificationRepository repository,
        ILogger<ProcessAlertNotificationHandler> logger,
        IConfiguration configuration)
    {
        _repository = repository;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task Handle(ProcessAlertNotificationCommand request, CancellationToken cancellationToken)
    {
        var notifications = new List<Notification>();

        // Get notification configuration
        var emailEnabled = _configuration.GetValue<bool>("Notifications:Email:Enabled", true);
        var teamsEnabled = _configuration.GetValue<bool>("Notifications:Teams:Enabled", true);
        var logEnabled = _configuration.GetValue<bool>("Notifications:Log:Enabled", true);

        // Generate notification message
        var (subject, body) = GenerateNotificationMessage(request.AlertTitle, request.AlertSeverity);

        // Create email notification
        if (emailEnabled)
        {
            var defaultEmail = _configuration.GetValue<string>("Notifications:Email:DefaultRecipient") ?? "admin@hospital.local";
            var emailNotification = Notification.CreateEmailNotification(
                alertId: request.AlertId,
                alertTitle: request.AlertTitle,
                alertSeverity: request.AlertSeverity,
                recipientEmail: defaultEmail,
                subject: subject,
                body: body);
            notifications.Add(emailNotification);
        }

        // Create Teams notification
        if (teamsEnabled)
        {
            var webhookUrl = _configuration.GetValue<string>("Notifications:Teams:WebhookUrl");
            if (!string.IsNullOrWhiteSpace(webhookUrl))
            {
                var teamsNotification = Notification.CreateTeamsNotification(
                    alertId: request.AlertId,
                    alertTitle: request.AlertTitle,
                    alertSeverity: request.AlertSeverity,
                    webhookUrl: webhookUrl,
                    subject: subject,
                    body: body);
                notifications.Add(teamsNotification);
            }
        }

        // Create log notification
        if (logEnabled)
        {
            var logNotification = Notification.CreateLogNotification(
                alertId: request.AlertId,
                alertTitle: request.AlertTitle,
                alertSeverity: request.AlertSeverity,
                subject: subject,
                body: body);
            notifications.Add(logNotification);
        }

        // Persist notifications
        if (notifications.Count > 0)
        {
            await _repository.AddBatchAsync(notifications, cancellationToken);

            _logger.LogInformation(
                "Created {Count} notifications for alert {AlertId}: Email={Email}, Teams={Teams}, Log={Log}",
                notifications.Count, request.AlertId, emailEnabled, teamsEnabled, logEnabled);
        }
        else
        {
            _logger.LogWarning("No notification channels enabled for alert {AlertId}", request.AlertId);
        }
    }

    private static (string subject, string body) GenerateNotificationMessage(string alertTitle, int alertSeverity)
    {
        var severityLabel = alertSeverity switch
        {
            0 => "INFO",
            1 => "WARNING",
            2 => "CRITICAL",
            _ => "UNKNOWN"
        };

        var subject = $"[{severityLabel}] {alertTitle}";

        var body = $@"Alert Notification
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Title: {alertTitle}
Severity: {severityLabel}
Timestamp: {DateTimeOffset.UtcNow:O}
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Please investigate and take appropriate action.

SmartOps Alert Service";

        return (subject, body);
    }
}

/// <summary>
/// Command to process an alert and create notifications.
/// </summary>
public sealed class ProcessAlertNotificationCommand : IRequest
{
    public Guid AlertId { get; set; }
    public string AlertTitle { get; set; } = null!;
    public int AlertSeverity { get; set; }
}