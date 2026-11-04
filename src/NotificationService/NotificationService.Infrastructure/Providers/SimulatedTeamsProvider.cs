using NotificationService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace NotificationService.Infrastructure.Providers;

public sealed class SimulatedTeamsProvider : ITeamsProvider
{
    private readonly ILogger<SimulatedTeamsProvider> _logger;

    public SimulatedTeamsProvider(ILogger<SimulatedTeamsProvider> logger)
    {
        _logger = logger;
    }

    public Task<bool> SendTeamsMessageAsync(string webhookUrl, string subject, string message, string priority, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("[SIMULATED TEAMS] Priority: {Priority}, Subject: {Subject}", priority, subject);
        _logger.LogInformation("[SIMULATED TEAMS] Message: {Message}", message);
        return Task.FromResult(true);
    }
}
