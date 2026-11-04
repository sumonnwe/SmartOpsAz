using NotificationService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace NotificationService.Infrastructure.Simulators;

public interface IEmailProvider
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}

public class EmailMessage
{
    public string To { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
}

public class EmailSimulator : IEmailProvider
{
    private readonly ILogger<EmailSimulator> _logger;

    public EmailSimulator(ILogger<EmailSimulator> logger)
    {
        _logger = logger;
    }

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[EMAIL SIMULATOR] Sending email to {To}\nSubject: {Subject}\nBody: {Body}",
            message.To,
            message.Subject,
            message.Body);

        // Simulate network delay
        await Task.Delay(100, cancellationToken);

        _logger.LogInformation("[EMAIL SIMULATOR] Email sent successfully to {To}", message.To);
    }
}