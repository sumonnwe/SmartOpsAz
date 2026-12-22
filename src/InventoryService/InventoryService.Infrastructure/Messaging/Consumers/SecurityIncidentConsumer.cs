using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace InventoryService.Infrastructure.Messaging.Consumers;

/// <summary>
/// Consumes SecurityIncidentDetectedV1 events from AccessMonitoringService.
/// Logs security incidents related to inventory/assets for audit trail.
/// </summary>
public sealed class SecurityIncidentConsumer : IConsumer<SecurityIncidentDetectedV1>
{
    private readonly ILogger<SecurityIncidentConsumer> _logger;

    public SecurityIncidentConsumer(ILogger<SecurityIncidentConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<SecurityIncidentDetectedV1> context)
    {
        var @event = context.Message;

        try
        {
            _logger.LogWarning(
                "Received SecurityIncidentDetectedV1 event: IncidentType={IncidentType}, Severity={Severity}, Location={Location}, CorrelationId={CorrelationId}",
                @event.IncidentType, @event.Severity, @event.Location, @event.CorrelationId);

            // TODO: Implement business logic to log security incidents in audit trail
            // - Record security event in audit log
            // - Flag related inventory items if applicable
            // - Alert administrators if high severity

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error processing SecurityIncidentDetectedV1 event");
            throw;
        }
    }
}
