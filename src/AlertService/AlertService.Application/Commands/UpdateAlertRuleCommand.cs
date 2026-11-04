using MediatR;

namespace AlertService.Application.Commands;

public class UpdateAlertRuleCommand : IRequest<AlertRuleDto>
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string Condition { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public List<string> NotificationChannels { get; set; } = new();
}
