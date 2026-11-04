using NotificationService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace NotificationService.Infrastructure.EmailProviders;

/// <summary>
/// Simulated email provider for Phase 1 development and testing.
/// Logs email operations without sending actual emails.
/// </summary>
public sealed class SimulatedEmailProvider : IEmailProvider
{
    private readonly ILogger<SimulatedEmailProvider> _logger;

    public SimulatedEmailProvider(ILogger<SimulatedEmailProvider> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public Task<bool> SendEmailAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(toEmail))
        {
            _logger.LogWarning("SendEmailAsync called with empty recipient email address.");
            return Task.FromResult(false);
        }

        _logger.LogInformation(
            "Simulated email sent to {ToEmail}. Subject: {Subject}. Body length: {BodyLength} characters.",
            toEmail,
            subject,
            body?.Length ?? 0);

        return Task.FromResult(true);
    }
}