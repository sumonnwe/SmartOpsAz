using Microsoft.Extensions.Logging;

namespace NotificationService.Infrastructure.Simulators;

public interface ITeamsProvider
{
    Task SendMessageAsync(TeamsMessage message, CancellationToken cancellationToken = default);
}

public class TeamsMessage
{
    public string WebhookUrl { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
}

public class TeamsSimulator : ITeamsProvider
{
    private readonly ILogger<TeamsSimulator> _logger;

    public TeamsSimulator(ILogger<TeamsSimulator> logger)
    {
        _logger = logger;
    }

    public async Task SendMessageAsync(TeamsMessage message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[TEAMS SIMULATOR] Posting to Teams\nTitle: {Title}\nMessage: {Message}\nSeverity: {Severity}",
            message.Title,
            message.Message,
            message.Severity);

        // Simulate network delay
        await Task.Delay(150, cancellationToken);

        _logger.LogInformation("[TEAMS SIMULATOR] Teams message posted successfully");
    }
}