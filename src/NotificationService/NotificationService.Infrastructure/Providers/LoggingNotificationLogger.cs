using NotificationService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace NotificationService.Infrastructure.Providers;

public sealed class LoggingNotificationLogger : INotificationLogger
{
    private readonly ILogger<LoggingNotificationLogger> _logger;

    public LoggingNotificationLogger(ILogger<LoggingNotificationLogger> logger)
    {
        _logger = logger;
    }

    public Task LogNotificationAsync(string subject, string body, string priority, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("[LOGGED NOTIFICATION] Priority: {Priority}, Subject: {Subject}", priority, subject);
        _logger.LogInformation("[LOGGED NOTIFICATION] Body: {Body}", body);
        return Task.CompletedTask;
    }
}
