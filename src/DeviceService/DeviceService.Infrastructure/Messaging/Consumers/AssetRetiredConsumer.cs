using MassTransit;
using DeviceService.Application.Events;
using DeviceService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace DeviceService.Infrastructure.Messaging.Consumers;

public class AssetRetiredConsumer : IConsumer<AssetRetiredEvent>
{
    private readonly IDeviceRepository _deviceRepository;
    private readonly ILogger<AssetRetiredConsumer> _logger;

    public AssetRetiredConsumer(IDeviceRepository deviceRepository, ILogger<AssetRetiredConsumer> logger)
    {
        _deviceRepository = deviceRepository;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<AssetRetiredEvent> context)
    {
        _logger.LogInformation(
            "Processing asset retirement for inventory item {InventoryId}, Asset: {AssetCode}",
            context.Message.InventoryId,
            context.Message.AssetCode);

        try
        {
            var devices = await _deviceRepository.SearchAsync(
                deviceCode: null,
                status: null,
                gatewayId: null,
                page: 1,
                pageSize: 1,
                cancellationToken: context.CancellationToken);

            var device = devices.FirstOrDefault(d => d.LinkedAssetId.ToString() == context.Message.InventoryId);

            if (device is null)
            {
                _logger.LogWarning(
                    "No device found for retired inventory item {InventoryId}",
                    context.Message.InventoryId);
                return;
            }

            device.UnlinkFromInventory(DateTimeOffset.UtcNow);
            await _deviceRepository.UpdateAsync(device, context.CancellationToken);

            _logger.LogInformation(
                "Device {DeviceId} unlinked from retired inventory item {InventoryId}",
                device.Id,
                context.Message.InventoryId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error processing asset retirement for inventory item {InventoryId}",
                context.Message.InventoryId);
            throw;
        }
    }
}