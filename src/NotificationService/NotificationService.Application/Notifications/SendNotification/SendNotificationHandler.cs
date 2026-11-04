using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using NotificationService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace NotificationService.Application.Notifications.SendNotification;

public sealed class SendNotificationHandler : IRequestHandler<SendNotificationCommand, SendNotificationResult>
{
    private readonly IEmailProvider _emailProvider;
    private readonly ILogger<SendNotificationHandler> _logger;

    public SendNotificationHandler(IEmailProvider emailProvider, ILogger<SendNotificationHandler> logger)
    {
        _emailProvider = emailProvider ?? throw new ArgumentNullException(nameof(emailProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<SendNotificationResult> Handle(SendNotificationCommand request, CancellationToken cancellationToken)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        try
        {
            var success = await _emailProvider.SendEmailAsync(
                request.Recipients,
                request.Subject,
                request.Body,
                cancellationToken);

            if (success)
            {
                _logger.LogInformation("Notification sent successfully to {Recipients}.", request.Recipients);
            }
            else
            {
                _logger.LogWarning("Failed to send notification to {Recipients}.", request.Recipients);
            }

            return new SendNotificationResult
            {
                NotificationId = Guid.NewGuid(),
                Status = success ? "Sent" : "Failed"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending notification to {Recipients}.", request.Recipients);
            return new SendNotificationResult
            {
                NotificationId = Guid.Empty,
                Status = $"Error: {ex.Message}"
            };
        }
    }
}
