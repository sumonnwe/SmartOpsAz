using MediatR;

namespace AccessMonitoringService.Application.AccessLogs.GetAccessLogById;

public sealed class GetAccessLogByIdQuery : IRequest<GetAccessLogByIdResult?>
{
    public Guid LogId { get; init; }

    public GetAccessLogByIdQuery(Guid logId)
    {
        LogId = logId;
    }
}
