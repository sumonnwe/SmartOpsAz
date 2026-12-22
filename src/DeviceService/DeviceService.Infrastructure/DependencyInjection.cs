using DeviceService.Application.Interfaces;
using DeviceService.Infrastructure.HttpClients;
using DeviceService.Infrastructure.Messaging;
using DeviceService.Infrastructure.Persistence;
using DeviceService.Infrastructure.Repositories;
using DeviceService.Infrastructure.Workers;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DeviceService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddDeviceInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connStr = configuration.GetConnectionString("DeviceDatabase")
            ?? configuration["DeviceDatabase:ConnectionString"]
            ?? throw new InvalidOperationException("Connection string 'DeviceDatabase' not configured.");

        services.AddDbContext<DeviceDbContext>(opts =>
        {
            opts.UseNpgsql(connStr, b => b.EnableRetryOnFailure());
        });

        services.AddScoped<IDeviceRepository, DeviceRepository>();
        //services.AddScoped<IEventPublisher, NoOpEventPublisher>();
        var rabbitMQEnabledSection = configuration.GetSection("RabbitMQ:Enabled");
        var rabbitMQEnabled = rabbitMQEnabledSection.Exists() && bool.TryParse(rabbitMQEnabledSection.Value, out var enabled) ? enabled : true;
        if (rabbitMQEnabled)
        {
            services.AddMassTransit(x =>
            {
                var rabbitHost = configuration["RabbitMQ:Host"] ?? "localhost";
                var rabbitUser = configuration["RabbitMQ:Username"] ?? "guest";
                var rabbitPassword = configuration["RabbitMQ:Password"] ?? "guest";
                var rabbitVhost = configuration["RabbitMQ:VHost"] ?? "/";

                // Parse port as integer and validate range
                if (!int.TryParse(configuration["RabbitMQ:Port"], out var rabbitPort) || rabbitPort < 1 || rabbitPort > 65535)
                {
                    throw new InvalidOperationException(
                        $"RabbitMQ:Port configuration is invalid. Expected an integer between 1 and 65535, got '{configuration["RabbitMQ:Port"]}'.");
                } 

                x.UsingRabbitMq((context, cfg) =>
                {
                    // Use URI-based host configuration with explicit port and virtual host
                    cfg.Host(new Uri($"rabbitmq://{rabbitHost}:{rabbitPort}/{rabbitVhost}"), h =>
                    {
                        h.Username(rabbitUser);
                        h.Password(rabbitPassword);
                    });

                    // Configure all consumers
                    cfg.ConfigureEndpoints(context);

                    // Retry policy: exponential backoff
                    cfg.UseMessageRetry(r =>
                    {
                        r.Exponential(
                            retryLimit: 3,
                            minInterval: TimeSpan.FromMilliseconds(100),
                            maxInterval: TimeSpan.FromSeconds(10),
                            intervalDelta: TimeSpan.FromMilliseconds(50));
                    });
                });
            });
        }
        else
        {
            // Use in-memory transport for testing
            services.AddMassTransit(x => x.UsingInMemory());
        }

        // HttpClient for InventoryService integration
        services.AddHttpClient<IInventoryServiceClient, InventoryServiceClient>((sp, client) =>
        {
            var inventoryUrl = configuration.GetValue<string>("InventoryService:BaseUrl")
                ?? "http://localhost:5102";
            client.BaseAddress = new Uri(inventoryUrl);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        // HttpClient for simulator to call back to DeviceService API
        services.AddHttpClient("DeviceServiceSimulator", client =>
        {
            var deviceServiceUrl = configuration.GetValue<string>("DeviceService:BaseUrl")
                ?? "http://localhost:5103";
            client.BaseAddress = new Uri(deviceServiceUrl);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        // Background workers
        services.AddHostedService<DeviceOfflineDetectionWorker>();
        services.AddHostedService<HeartbeatSimulatorService>();

        return services;
    }
}

/// <summary>
/// Observer for RabbitMQ endpoint configuration events (used for logging).
/// </summary>
/*
internal sealed class EndpointConfigurationObserver : IEndpointConfigurationObserver
{
    public void EndpointConfigured<T>(IEndpointConfigurator configurator) where T : class
    {
        // Log or perform custom actions on endpoint configuration
    }

    void IEndpointConfigurationObserver.EndpointConfigured<T>(T configurator)
    {
        throw new NotImplementedException();
    }
}
*/