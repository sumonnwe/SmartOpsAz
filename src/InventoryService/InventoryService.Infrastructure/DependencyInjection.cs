//csharp src/InventoryService/InventoryService.Infrastructure/DependencyInjection.cs
using InventoryService.Application.Interfaces;
using InventoryService.Infrastructure.Messaging;
using InventoryService.Infrastructure.Messaging.Consumers;
using InventoryService.Infrastructure.Persistence;
using InventoryService.Infrastructure.Repositories;
using MassTransit; 
using MassTransit.RabbitMqTransport;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace InventoryService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var conn = configuration.GetConnectionString("InventoryDatabase") ??
                   configuration["InventoryDatabase:ConnectionString"] ??
                   throw new InvalidOperationException("Connection string 'InventoryDatabase' not configured.");

        services.AddDbContext<InventoryDbContext>(opts =>
        {
            opts.UseNpgsql(conn, b => b.EnableRetryOnFailure());
        });

        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddScoped<IInventoryMovementRepository, InventoryMovementRepository>();

        // Check if RabbitMQ is enabled
        var rabbitMQEnabledSection = configuration.GetSection("RabbitMQ:Enabled");
        var rabbitMQEnabled = rabbitMQEnabledSection.Exists() && bool.TryParse(rabbitMQEnabledSection.Value, out var enabled) ? enabled : true;

        if (rabbitMQEnabled)
        {
            // Register MassTransit with RabbitMQ transport
            services.AddMassTransit(x =>
            {
                x.SetKebabCaseEndpointNameFormatter();

                // Register consumers for incoming events
                x.AddConsumer<DeviceOfflineConsumer>();
                x.AddConsumer<DeviceRecoveredConsumer>();
                x.AddConsumer<SecurityIncidentConsumer>();

                x.UsingRabbitMq((context, cfg) =>
                {
                    var host = configuration["RabbitMQ:Host"] ?? "localhost";
                    var username = configuration["RabbitMQ:Username"] ?? "guest";
                    var password = configuration["RabbitMQ:Password"] ?? "guest";
                    var port = ushort.TryParse(configuration["RabbitMQ:Port"], out var p) ? p : (ushort)5672;
                    var vhost = configuration["RabbitMQ:VHost"] ?? "/";

                    cfg.Host(new Uri($"rabbitmq://{host}:{port}{vhost}"), h =>
                    {
                        h.Username(username);
                        h.Password(password);
                    });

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

            // Event publishing via RabbitMQ
            services.AddScoped<IEventPublisher, RabbitMQEventPublisher>();
        }
        else
        {
            // Use in-memory transport for testing
            services.AddMassTransit(x =>
            {
                // Register consumers for in-memory transport
                x.AddConsumer<DeviceOfflineConsumer>();
                x.AddConsumer<DeviceRecoveredConsumer>();
                x.AddConsumer<SecurityIncidentConsumer>();

                x.UsingInMemory();
            });

            // Event publishing no-op for development
            services.AddScoped<IEventPublisher, NoOpEventPublisher>();
        }

        return services;
    }
}