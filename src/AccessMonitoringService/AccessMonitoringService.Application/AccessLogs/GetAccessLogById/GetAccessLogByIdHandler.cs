using MediatR;
using AccessMonitoringService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AccessMonitoringService.Application.AccessLogs.GetAccessLogById;

public sealed class GetAccessLogByIdHandler : IRequestHandler<GetAccessLogByIdQuery, GetAccessLogByIdResult?>
{
    private readonly IDoorAccessLogRepository _repository;
    private readonly ILogger<GetAccessLogByIdHandler> _logger;

    public GetAccessLogByIdHandler(IDoorAccessLogRepository repository, ILogger<GetAccessLogByIdHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<GetAccessLogByIdResult?> Handle(GetAccessLogByIdQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching access log {LogId}", request.LogId);

        var log = await _repository.GetByIdAsync(request.LogId, cancellationToken);

        if (log == null || log.IsDeleted)
        {
            _logger.LogWarning("Access log {LogId} not found", request.LogId);
            return null;
        }

        return new GetAccessLogByIdResult
        {
            Id = log.Id,
            DoorId = log.DoorId,
            DoorName = log.DoorName,
            CardId = log.CardId,
            UserId = log.UserId,
            PersonName = log.PersonName,
            AccessType = (int)log.AccessType,
            AccessTime = log.AccessTime,
            Location = log.Location,
            IsAlertGenerated = log.IsAlertGenerated,
            CreatedAt = log.CreatedAt
        };
    }
}
