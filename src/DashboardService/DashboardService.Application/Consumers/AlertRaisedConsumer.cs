using DashboardService.Domain.ReadModels;
using DashboardService.Infrastructure.Redis;
using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace DashboardService.Application.Consumers;

/// <summary>
/// Consumes AlertRaisedV1 events and creates new alert read models.
/// Implements idempotent processing to handle duplicate events.
/// Increments active alert count in the dashboard.
/// </summary>
public sealed class AlertRaisedConsumer : IConsumer<AlertRaisedV1>
{
    private readonly IRedisProjectionStore _projectionStore;
    private readonly ILogger<AlertRaisedConsumer> _logger;

    public AlertRaisedConsumer(
        IRedisProjectionStore projectionStore,
        ILogger<AlertRaisedConsumer> logger)
    {
        _projectionStore = projectionStore ?? throw new ArgumentNullException(nameof(projectionStore));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Consume(ConsumeContext<AlertRaisedV1> context)
    {
        var @event = context.Message;

        try
        {
            _logger.LogInformation(
                "Consuming AlertRaisedV1 event. AlertId={AlertId}, Title={Title}, Severity={Severity}, CorrelationId={CorrelationId}",
                @event.AlertId, @event.Title, @event.Severity, @event.CorrelationId);

            // Check if alert already exists in read model
            var existing = await _projectionStore.GetAlertAsync(@event.AlertId);

            if (existing != null)
            {
                // Idempotency check: skip if we've already processed this event or a newer one
                if (existing.EventVersion >= @event.EventVersion)
                {
                    _logger.LogInformation(
                        "Skipping out-of-order or duplicate AlertRaisedV1 event. " +
                        "AlertId={AlertId}, CurrentVersion={CurrentVersion}, EventVersion={EventVersion}",
                        @event.AlertId, existing.EventVersion, @event.EventVersion);
                    return;
                }
            }

            // Create or update alert read model
            var alertReadModel = new AlertReadModel
            {
                AlertId = @event.AlertId,
                Title = @event.Title,
                Severity = @event.Severity,
                Status = "Active",
                SourceService = @event.SourceService,
                SourceEventId = @event.SourceEventId,
                CreatedAtUtc = @event.OccurredAtUtc,
                UpdatedAtUtc = @event.OccurredAtUtc,
                EventVersion = @event.EventVersion
            };

            await _projectionStore.UpdateAlertAsync(alertReadModel);

            _logger.LogInformation(
                "Alert raised event processed. AlertId={AlertId}, Title={Title}, Status=Active",
                @event.AlertId, @event.Title);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error consuming AlertRaisedV1 event. AlertId={AlertId}, Title={Title}",
                @event.AlertId, @event.Title);
            throw;
        }
    }
}
