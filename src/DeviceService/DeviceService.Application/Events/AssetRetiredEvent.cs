namespace DeviceService.Application.Events;

public record AssetRetiredEvent
{
    public string InventoryId { get; init; } = string.Empty;
    public string AssetCode { get; init; } = string.Empty;
    public DateTime RetiredAt { get; init; }
    public string Reason { get; init; } = string.Empty;
}   