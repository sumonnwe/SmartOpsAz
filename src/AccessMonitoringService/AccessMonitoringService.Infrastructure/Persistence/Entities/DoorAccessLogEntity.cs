namespace AccessMonitoringService.Infrastructure.Persistence.Entities;

public sealed class DoorAccessLogEntity
{
    public Guid Id { get; set; }
    public string DoorId { get; set; } = null!;
    public string DoorName { get; set; } = null!;
    public string? CardId { get; set; }
    public string? UserId { get; set; }
    public string? PersonName { get; set; }
    public int AccessType { get; set; }
    public DateTime AccessTime { get; set; }
    public string? Location { get; set; }
    public string? Notes { get; set; }
    public bool IsAlertGenerated { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}
