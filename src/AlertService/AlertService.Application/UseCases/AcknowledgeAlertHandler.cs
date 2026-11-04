using MediatR;
using AlertService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AlertService.Application.UseCases;

/// <summary>
/// Command handler for acknowledging an alert.
/// </summary>
public sealed class AcknowledgeAlertHandler : IRequestHandler<AcknowledgeAlertCommand>
{
    private readonly IAlertRepository _repository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<AcknowledgeAlertHandler> _logger;

    public AcknowledgeAlertHandler(
        IAlertRepository repository,
        IEventPublisher eventPublisher,
        ILogger<AcknowledgeAlertHandler> logger)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task Handle(AcknowledgeAlertCommand request, CancellationToken cancellationToken)
    {
        var alert = await _repository.GetByIdAsync(request.AlertId, cancellationToken)
            ?? throw new InvalidOperationException($"Alert with ID {request.AlertId} not found.");

        alert.Acknowledge(request.UserId);

        await _repository.UpdateAsync(alert, cancellationToken);

        // Publish domain events
        foreach (var @event in alert.Events)
        {
            await _eventPublisher.PublishAsync(@event, cancellationToken);
        }

        alert.ClearEvents();

        _logger.LogInformation(
            "Alert acknowledged: AlertId={AlertId}, AcknowledgedBy={UserId}",
            alert.Id, request.UserId);
    }
}

/// <summary>
/// Command to acknowledge an alert.
/// </summary>
public sealed class AcknowledgeAlertCommand : IRequest
{
    public Guid AlertId { get; set; }
    public string UserId { get; set; } = null!;
}