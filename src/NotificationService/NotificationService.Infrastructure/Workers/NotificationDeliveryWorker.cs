using MediatR;
using NotificationService.Application.Interfaces;
using NotificationService.Application.UseCases;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace NotificationService.Infrastructure.Workers;

/// <summary>
/// Background worker that periodically delivers pending notifications.
/// Runs every 5 seconds to check for pending notifications.
/// Respects the 30-second SLA for critical notifications.
/// </summary>
public sealed class NotificationDeliveryWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<NotificationDeliveryWorker> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromSeconds(5);

    public NotificationDeliveryWorker(IServiceProvider serviceProvider, ILogger<NotificationDeliveryWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("NotificationDeliveryWorker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingNotificationsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing pending notifications");
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }

        _logger.LogInformation("NotificationDeliveryWorker stopped");
    }

    private async Task ProcessPendingNotificationsAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var pendingNotifications = await repository.GetPendingNotificationsAsync(cancellationToken);

        if (pendingNotifications.Count == 0)
            return;

        _logger.LogInformation(
            "Processing {Count} pending notifications",
            pendingNotifications.Count);

        foreach (var notification in pendingNotifications)
        {
            try
            {
                var command = new DeliverNotificationCommand { NotificationId = notification.Id };
                await mediator.Send(command, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error delivering notification {NotificationId}",
                    notification.Id);
            }
        }
    }
}