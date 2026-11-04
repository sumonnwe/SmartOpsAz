using NotificationService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace NotificationService.Infrastructure.Providers;

public sealed class SimulatedEmailProvider : IEmailProvider
{
    private readonly ILogger<SimulatedEmailProvider> _logger;

    public SimulatedEmailProvider(ILogger<SimulatedEmailProvider> logger)
    {
        _logger = logger;
    }

    public Task<bool> SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("[SIMULATED EMAIL] To: {To}, Subject: {Subject}", to, subject);
        _logger.LogInformation("[SIMULATED EMAIL] Body: {Body}", body);
        return Task.FromResult(true);
    }
}
