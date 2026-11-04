namespace NotificationService.Application.Interfaces;

public interface ITeamsProvider
{
    Task<bool> SendTeamsMessageAsync(string webhookUrl, string subject, string message, string priority, CancellationToken cancellationToken = default);
}
