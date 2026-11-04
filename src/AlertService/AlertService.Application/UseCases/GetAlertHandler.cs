using MediatR;
using AlertService.Application.DTOs;
using AlertService.Application.Interfaces;

namespace AlertService.Application.UseCases;

/// <summary>
/// Query handler to retrieve an alert by ID.
/// </summary>
public sealed class GetAlertHandler : IRequestHandler<GetAlertQuery, AlertDto>
{
    private readonly IAlertRepository _repository;

    public GetAlertHandler(IAlertRepository repository)
    {
        _repository = repository;
    }

    public async Task<AlertDto> Handle(GetAlertQuery request, CancellationToken cancellationToken)
    {
        var alert = await _repository.GetByIdAsync(request.AlertId, cancellationToken)
            ?? throw new InvalidOperationException($"Alert with ID {request.AlertId} not found.");

        return MapToDto(alert);
    }

    private static AlertDto MapToDto(dynamic alert)
    {
        return new AlertDto
        {
            AlertId = alert.Id,
            Source = alert.Source,
            Severity = alert.Severity,
            Status = alert.Status,
            Title = alert.Title,
            Message = alert.Message,
            RelatedDeviceId = alert.RelatedDeviceId,
            RelatedSensorId = alert.RelatedSensorId,
            RelatedAssetId = alert.RelatedAssetId,
            CreatedAtUtc = alert.CreatedAtUtc,
            AcknowledgedAtUtc = alert.AcknowledgedAtUtc,
            AcknowledgedByUserId = alert.AcknowledgedByUserId,
            ResolvedAtUtc = alert.ResolvedAtUtc,
            ResolvedByUserId = alert.ResolvedByUserId,
            ResolutionNotes = alert.ResolutionNotes
        };
    }
}

/// <summary>
/// Query to retrieve an alert by ID.
/// </summary>
public sealed class GetAlertQuery : IRequest<AlertDto>
{
    public Guid AlertId { get; set; }

    public GetAlertQuery(Guid alertId)
    {
        AlertId = alertId;
    }
}