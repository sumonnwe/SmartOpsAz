using MediatR;
using AlertService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AlertService.Application.UseCases;

/// <summary>
/// Command handler for resolving an alert.
/// </summary>
public sealed class ResolveAlertHandler : IRequestHandler<ResolveAlertCommand>
{
    private readonly IAlertRepository _repository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<ResolveAlertHandler> _logger;

    public ResolveAlertHandler(
        IAlertRepository repository,
        IEventPublisher eventPublisher,
        ILogger<ResolveAlertHandler> logger)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task Handle(ResolveAlertCommand request, CancellationToken cancellationToken)
    {
        var alert = await _repository.GetByIdAsync(request.AlertId, cancellationToken)
            ?? throw new InvalidOperationException($"Alert with ID {request.AlertId} not found.");

        alert.Resolve(request.UserId, request.ResolutionNotes);

        await _repository.UpdateAsync(alert, cancellationToken);

        // Publish domain events
        foreach (var @event in alert.Events)
        {
            await _eventPublisher.PublishAsync(@event, cancellationToken);
        }

        alert.ClearEvents();

        _logger.LogInformation(
            "Alert resolved: AlertId={AlertId}, ResolvedBy={UserId}",
            alert.Id, request.UserId);
    }
}

/// <summary>
/// Command to resolve an alert.
/// </summary>
public sealed class ResolveAlertCommand : IRequest
{
    public Guid AlertId { get; set; }
    public string UserId { get; set; } = null!;
    public string? ResolutionNotes { get; set; }
}