using MediatR;
using NotificationService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace NotificationService.Application.Notifications.GetNotificationById;

public sealed class GetNotificationByIdHandler : IRequestHandler<GetNotificationByIdQuery, GetNotificationByIdResult?>
{
    private readonly INotificationRepository _repository;
    private readonly ILogger<GetNotificationByIdHandler> _logger;

    public GetNotificationByIdHandler(INotificationRepository repository, ILogger<GetNotificationByIdHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<GetNotificationByIdResult?> Handle(GetNotificationByIdQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching notification {NotificationId}", request.NotificationId);

        var notification = await _repository.GetByIdAsync(request.NotificationId, cancellationToken);

        if (notification == null || notification.IsDeleted)
        {
            _logger.LogWarning("Notification {NotificationId} not found", request.NotificationId);
            return null;
        }

        return new GetNotificationByIdResult
        {
            Id = notification.Id,
            Recipients = notification.Recipients,
            Subject = notification.Subject,
            Body = notification.Body,
            Channel = (int)notification.Channel,
            Priority = (int)notification.Priority,
            Status = (int)notification.Status,
            CreatedAt = notification.CreatedAt,
            SentAt = notification.SentAt
        };
    }
}
