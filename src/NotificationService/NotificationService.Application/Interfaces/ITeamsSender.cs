namespace NotificationService.Application.Interfaces;

/// <summary>
/// Interface for sending Teams webhook notifications.
/// </summary>
public interface ITeamsSender
{
    /// <summary>
    /// Sends a Teams notification to a webhook.
    /// </summary>
    Task<bool> SendAsync(string webhookUrl, string subject, string body, int severity, CancellationToken cancellationToken = default);
}