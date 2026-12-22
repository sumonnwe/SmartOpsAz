using AccessMonitoringService.Application.Interfaces;
using AccessMonitoringService.Infrastructure.Repositories;
using AccessMonitoringService.Infrastructure.Persistence;
using AccessMonitoringService.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MassTransit;

namespace AccessMonitoringService.Infrastructure;

/// <summary>
/// Dependency injection configuration for AccessMonitoringService Infrastructure layer.
/// Registers DbContext, repositories, and data access services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds infrastructure services to the dependency injection container.
    /// </summary>
    /// <param name="services">The service collection to register services in.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Get connection string from configuration
        var connectionString = configuration.GetConnectionString("AccessMonitoringDatabase") 
            ?? throw new InvalidOperationException("Connection string 'AccessMonitoringDatabase' is not configured.");

        // Register DbContext
        services.AddDbContext<AccessMonitoringDbContext>(options =>
        {
            options.UseNpgsql(connectionString, b => b.EnableRetryOnFailure());
        });

        // Register repositories
        services.AddScoped<IDoorAccessLogRepository, DoorAccessLogRepository>();

        // MassTransit / RabbitMQ
        var rabbitMQEnabledSection = configuration.GetSection("RabbitMQ:Enabled");
        var rabbitMQEnabled = rabbitMQEnabledSection.Exists() && bool.TryParse(rabbitMQEnabledSection.Value, out var enabled) ? enabled : true;
        if (rabbitMQEnabled)
        {
            services.AddMassTransit(x =>
            {
                var rabbitHost = configuration["RabbitMQ:Host"] ?? "localhost";
                var rabbitPort = configuration["RabbitMQ:Port"] ?? "5672";
                var rabbitUser = configuration["RabbitMQ:Username"] ?? "guest";
                var rabbitPassword = configuration["RabbitMQ:Password"] ?? "guest";
                var rabbitVhost = configuration["RabbitMQ:VHost"] ?? "/";

                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(rabbitHost, rabbitPort, rabbitVhost, h =>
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

        // Event Publisher
        services.AddScoped<IEventPublisher, RabbitMQEventPublisher>();

        return services;
    }
}
