namespace NotificationService.Application.Interfaces;

/// <summary>
/// Interface for sending email notifications.
/// </summary>
public interface IEmailSender
{
    /// <summary>
    /// Sends an email notification.
    /// </summary>
    Task<bool> SendAsync(string recipientEmail, string subject, string body, CancellationToken cancellationToken = default);
}