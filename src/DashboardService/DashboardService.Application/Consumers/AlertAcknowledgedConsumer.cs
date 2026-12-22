using DashboardService.Infrastructure.Redis;
using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace DashboardService.Application.Consumers;

/// <summary>
/// Consumes AlertAcknowledgedV1 events and updates alert read models.
/// Implements idempotent processing to handle duplicate events.
/// Tracks alert acknowledgement in the dashboard.
/// </summary>
public sealed class AlertAcknowledgedConsumer : IConsumer<AlertAcknowledgedV1>
{
    private readonly IRedisProjectionStore _projectionStore;
    private readonly ILogger<AlertAcknowledgedConsumer> _logger;

    public AlertAcknowledgedConsumer(
        IRedisProjectionStore projectionStore,
        ILogger<AlertAcknowledgedConsumer> logger)
    {
        _projectionStore = projectionStore ?? throw new ArgumentNullException(nameof(projectionStore));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Consume(ConsumeContext<AlertAcknowledgedV1> context)
    {
        var @event = context.Message;

        try
        {
            _logger.LogInformation(
                "Consuming AlertAcknowledgedV1 event. AlertId={AlertId}, AcknowledgedBy={UserId}, CorrelationId={CorrelationId}",
                @event.AlertId, @event.AcknowledgedByUserId, @event.CorrelationId);

            // Get existing alert
            var alert = await _projectionStore.GetAlertAsync(@event.AlertId);

            if (alert == null)
            {
                _logger.LogWarning(
                    "Alert not found in read model for acknowledge event. AlertId={AlertId}",
                    @event.AlertId);
                return;
            }

            // Idempotency check: skip if alert is already acknowledged or resolved
            if (alert.Status.Equals("Acknowledged", StringComparison.OrdinalIgnoreCase) ||
                alert.Status.Equals("Resolved", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogInformation(
                    "Alert already acknowledged or resolved. AlertId={AlertId}, CurrentStatus={Status}",
                    @event.AlertId, alert.Status);
                return;
            }

            // Update alert to acknowledged
            var updated = alert with
            {
                Status = "Acknowledged",
                AcknowledgedAtUtc = @event.AcknowledgedAtUtc,
                AcknowledgedByUserId = @event.AcknowledgedByUserId,
                UpdatedAtUtc = @event.OccurredAtUtc
            };

            await _projectionStore.UpdateAlertAsync(updated);

            _logger.LogInformation(
                "Alert acknowledged event processed. AlertId={AlertId}, AcknowledgedBy={UserId}",
                @event.AlertId, @event.AcknowledgedByUserId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error consuming AlertAcknowledgedV1 event. AlertId={AlertId}",
                @event.AlertId);
            throw;
        }
    }
}
