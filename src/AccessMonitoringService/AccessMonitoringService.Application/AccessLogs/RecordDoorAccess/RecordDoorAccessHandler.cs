using MediatR;
using AccessMonitoringService.Application.Interfaces;
using AccessMonitoringService.Domain.Entities;
using AccessMonitoringService.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace AccessMonitoringService.Application.AccessLogs.RecordDoorAccess;

public sealed class RecordDoorAccessHandler : IRequestHandler<RecordDoorAccessCommand, RecordDoorAccessResult>
{
    private readonly IDoorAccessLogRepository _repository;
    private readonly ILogger<RecordDoorAccessHandler> _logger;

    public RecordDoorAccessHandler(IDoorAccessLogRepository repository, ILogger<RecordDoorAccessHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<RecordDoorAccessResult> Handle(RecordDoorAccessCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Recording door access for {DoorId}, AccessType: {AccessType}", request.DoorId, request.AccessType);

        var accessLog = DoorAccessLog.Create(
            request.DoorId,
            request.DoorName,
            (DoorAccessType)request.AccessType,
            request.AccessTime,
            request.CardId,
            request.UserId,
            request.PersonName,
            request.Location,
            request.Notes);

        // Mark alert if unauthorized or forced open
        if (request.AccessType == (int)DoorAccessType.Unauthorized || request.AccessType == (int)DoorAccessType.ForcedOpen)
        {
            accessLog.MarkAlertGenerated();
            _logger.LogWarning("Unauthorized access detected at {DoorId}", request.DoorId);
        }

        await _repository.AddAsync(accessLog, cancellationToken);

        return new RecordDoorAccessResult
        {
            LogId = accessLog.Id,
            DoorId = accessLog.DoorId,
            AccessType = (int)accessLog.AccessType,
            AccessTime = accessLog.AccessTime
        };
    }
}
