using DashboardService.Infrastructure.Redis;
using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace DashboardService.Application.Consumers;

/// <summary>
/// Consumes AlertResolvedV1 events and updates alert read models.
/// Implements idempotent processing to handle duplicate events.
/// Decrements active alert count when alerts are resolved.
/// </summary>
public sealed class AlertResolvedConsumer : IConsumer<AlertResolvedV1>
{
    private readonly IRedisProjectionStore _projectionStore;
    private readonly ILogger<AlertResolvedConsumer> _logger;

    public AlertResolvedConsumer(
        IRedisProjectionStore projectionStore,
        ILogger<AlertResolvedConsumer> logger)
    {
        _projectionStore = projectionStore ?? throw new ArgumentNullException(nameof(projectionStore));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Consume(ConsumeContext<AlertResolvedV1> context)
    {
        var @event = context.Message;

        try
        {
            _logger.LogInformation(
                "Consuming AlertResolvedV1 event. AlertId={AlertId}, ResolvedBy={UserId}, CorrelationId={CorrelationId}",
                @event.AlertId, @event.ResolvedByUserId, @event.CorrelationId);

            // Get existing alert
            var alert = await _projectionStore.GetAlertAsync(@event.AlertId);

            if (alert == null)
            {
                _logger.LogWarning(
                    "Alert not found in read model for resolve event. AlertId={AlertId}",
                    @event.AlertId);
                return;
            }

            // Idempotency check: skip if alert is already resolved
            if (alert.Status.Equals("Resolved", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogInformation(
                    "Alert already resolved. AlertId={AlertId}",
                    @event.AlertId);
                return;
            }

            // Update alert to resolved
            var updated = alert with
            {
                Status = "Resolved",
                ResolvedAtUtc = @event.ResolvedAtUtc,
                ResolvedByUserId = @event.ResolvedByUserId,
                ResolutionNotes = @event.ResolutionNotes,
                UpdatedAtUtc = @event.OccurredAtUtc
            };

            await _projectionStore.UpdateAlertAsync(updated);

            _logger.LogInformation(
                "Alert resolved event processed. AlertId={AlertId}, ResolvedBy={UserId}",
                @event.AlertId, @event.ResolvedByUserId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error consuming AlertResolvedV1 event. AlertId={AlertId}",
                @event.AlertId);
            throw;
        }
    }
}
