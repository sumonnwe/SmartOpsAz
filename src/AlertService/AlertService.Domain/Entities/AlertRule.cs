namespace AlertService.Domain.Entities;

public class AlertRule
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string Condition { get; set; } = string.Empty; // JSON-based condition
    public string Severity { get; set; } = "info";
    public bool IsEnabled { get; set; } = true;
    public List<string> NotificationChannels { get; set; } = new(); // email, teams, sms
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}