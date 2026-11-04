using NotificationService.Application.Interfaces;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace NotificationService.Infrastructure.Senders;

/// <summary>
/// Simulated Teams webhook sender for development/testing.
/// Logs webhook payloads instead of sending to real Teams.
/// </summary>
public sealed class SimulatedTeamsSender : ITeamsSender
{
    private readonly ILogger<SimulatedTeamsSender> _logger;

    public SimulatedTeamsSender(ILogger<SimulatedTeamsSender> logger)
    {
        _logger = logger;
    }

    public Task<bool> SendAsync(string webhookUrl, string subject, string body, int severity, CancellationToken cancellationToken = default)
    {
        var severityLabel = severity switch
        {
            0 => "INFO",
            1 => "WARNING",
            2 => "CRITICAL",
            _ => "UNKNOWN"
        };

        // Simulate Teams Adaptive Card JSON payload
        var teamsPayload = new
        {
            @type = "MessageCard",
            @context = "https://schema.org/extensions",
            summary = subject,
            themeColor = GetThemeColor(severity),
            sections = new[]
            {
                new
                {
                    activityTitle = subject,
                    activitySubtitle = $"Severity: {severityLabel}",
                    facts = new[]
                    {
                        new { name = "Timestamp", value = DateTimeOffset.UtcNow }
                    },
                    text = body
                }
            }
        };

        var jsonPayload = JsonSerializer.Serialize(teamsPayload, new JsonSerializerOptions { WriteIndented = true });

        _logger.LogInformation(
            "SIMULATED TEAMS WEBHOOK - URL: {Url} | Payload:\n{Payload}",
            webhookUrl,
            jsonPayload);

        return Task.FromResult(true);
    }

    private static string GetThemeColor(int severity)
    {
        return severity switch
        {
            0 => "0078D4",  // Blue (Info)
            1 => "FFB900",  // Amber (Warning)
            2 => "D83B01",  // Red (Critical)
            _ => "737373"   // Gray (Unknown)
        };
    }
}