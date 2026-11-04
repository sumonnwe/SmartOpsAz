namespace DeviceService.Domain.Entities;

public class Device
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string DeviceCode { get; set; } = string.Empty;
    public string? InventoryId { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Status { get; set; } = "online";
    public DateTime? LastSeenAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public void UnlinkFromInventory()
    {
        InventoryId = null;
        Status = "unlinked";
        UpdatedAt = DateTime.UtcNow;
    }
}