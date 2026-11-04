using NotificationService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace NotificationService.Infrastructure.Senders;

/// <summary>
/// Simulated email sender for development/testing.
/// Logs emails instead of sending to real SMTP.
/// </summary>
public sealed class SimulatedEmailSender : IEmailSender
{
    private readonly ILogger<SimulatedEmailSender> _logger;

    public SimulatedEmailSender(ILogger<SimulatedEmailSender> logger)
    {
        _logger = logger;
    }

    public Task<bool> SendAsync(string recipientEmail, string subject, string body, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "SIMULATED EMAIL - To: {To} | Subject: {Subject} | Body (truncated): {Body}",
            recipientEmail,
            subject,
            body.Length > 100 ? body[..100] + "..." : body);

        return Task.FromResult(true);
    }
}