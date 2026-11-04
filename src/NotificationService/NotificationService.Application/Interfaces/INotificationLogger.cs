namespace NotificationService.Application.Interfaces;

public interface INotificationLogger
{
    Task LogNotificationAsync(string subject, string body, string priority, CancellationToken cancellationToken = default);
}
