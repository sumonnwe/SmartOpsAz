using MediatR;
using AlertService.Application.DTOs;
using AlertService.Application.Interfaces;

namespace AlertService.Application.UseCases;

/// <summary>
/// Query handler to retrieve active alerts.
/// </summary>
public sealed class GetActiveAlertsHandler : IRequestHandler<GetActiveAlertsQuery, List<AlertDto>>
{
    private readonly IAlertRepository _repository;

    public GetActiveAlertsHandler(IAlertRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<AlertDto>> Handle(GetActiveAlertsQuery request, CancellationToken cancellationToken)
    {
        var alerts = await _repository.GetActiveAlertsAsync(cancellationToken);
        return alerts.Select(MapToDto).ToList();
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
/// Query to retrieve active alerts.
/// </summary>
public sealed class GetActiveAlertsQuery : IRequest<List<AlertDto>>
{
}