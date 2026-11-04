using MediatR;

namespace NotificationService.Application.Notifications.GetNotificationById;

public sealed class GetNotificationByIdQuery : IRequest<GetNotificationByIdResult?>
{
    public Guid NotificationId { get; init; }

    public GetNotificationByIdQuery(Guid notificationId)
    {
        NotificationId = notificationId;
    }
}
