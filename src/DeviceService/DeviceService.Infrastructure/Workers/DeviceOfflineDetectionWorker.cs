using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using DeviceService.Application.Interfaces;

namespace DeviceService.Infrastructure.Workers;

public class DeviceOfflineDetectionWorker : BackgroundService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<DeviceOfflineDetectionWorker> _logger;
    private readonly TimeSpan _scanInterval;
    private readonly int _offlineThresholdSeconds;

    public DeviceOfflineDetectionWorker(
        IServiceScopeFactory serviceScopeFactory,
        ILogger<DeviceOfflineDetectionWorker> logger,
        IConfiguration config)
    {
        _serviceScopeFactory = serviceScopeFactory ?? throw new ArgumentNullException(nameof(serviceScopeFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        
        _scanInterval = TimeSpan.FromSeconds(
            config?.GetValue<int?>("DeviceService:OfflineDetectionIntervalSeconds") ?? 60);
        
        _offlineThresholdSeconds = 
            config?.GetValue<int?>("DeviceService:OfflineThresholdSeconds") ?? 300;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "DeviceOfflineDetectionWorker started. ScanInterval={Interval}s, OfflineThreshold={Threshold}s",
            _scanInterval.TotalSeconds, 
            _offlineThresholdSeconds);

        using var timer = new PeriodicTimer(_scanInterval);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await ScanAndMarkOfflineDevicesAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("DeviceOfflineDetectionWorker is stopping.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception in DeviceOfflineDetectionWorker.");
            throw;
        }
        finally
        {
            timer.Dispose();
        }
    }

    private async Task ScanAndMarkOfflineDevicesAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceScopeFactory.CreateScope();
            
            var repo = scope.ServiceProvider.GetRequiredService<IDeviceRepository>();
            var eventPublisher = scope.ServiceProvider.GetRequiredService<IEventPublisher>();

            if (repo is null)
            {
                _logger.LogError("IDeviceRepository is not registered in the dependency container.");
                return;
            }

            if (eventPublisher is null)
            {
                _logger.LogError("IEventPublisher is not registered in the dependency container.");
                return;
            }

            var now = DateTimeOffset.UtcNow;
            var thresholdTime = now.AddSeconds(-_offlineThresholdSeconds);

            var offlineDevices = await repo.GetDevicesWithLastHeartbeatBeforeAsync(
                thresholdTime, 
                cancellationToken);

            if (offlineDevices is null || !offlineDevices.Any())
            {
                _logger.LogDebug("No offline devices detected.");
                return;
            }

            _logger.LogInformation("Found {Count} offline devices to process.", offlineDevices.Count);

            foreach (var device in offlineDevices)
            {
                try
                {
                    _logger.LogInformation(
                        "Marking device {DeviceId} ({Code}) as offline. LastHB={LastHB}",
                        device.Id, 
                        device.DeviceCode, 
                        device.LastHeartbeatAtUtc);

                    device.MarkOffline(now);
                    await repo.UpdateAsync(device, cancellationToken);

                    // Publish offline event to message bus
                    await PublishDeviceOfflineEventAsync(
                        eventPublisher,
                        device,
                        now,
                        cancellationToken);

                    _logger.LogInformation(
                        "Successfully processed offline device {DeviceId}.",
                        device.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error processing offline device {DeviceId}. Continuing with next device.",
                        device.Id);
                    // Continue processing other devices even if one fails
                    continue;
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("ScanAndMarkOfflineDevicesAsync was cancelled.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, 
                "Error scanning devices for offline detection. Will retry on next interval.");
        }
    }

    private async Task PublishDeviceOfflineEventAsync(
        IEventPublisher eventPublisher,
        dynamic device,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        try
        {
            await eventPublisher.PublishDeviceOfflineAsync(
                device.Id,
                device.DeviceCode,
                device.LinkedAssetId,
                device.LastHeartbeatAtUtc ?? now,
                _offlineThresholdSeconds,
                Guid.NewGuid(),
                cancellationToken);

            _logger.LogDebug("Published DeviceOffline event for device ." );
        }
        catch (Exception ex)
        {
            _logger.LogError( "Failed to publish DeviceOffline event for device  ." );
            throw;
        }
    }
}