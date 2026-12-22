using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks; // Add this using directive 
using MassTransit;
using FluentValidation;
using AlertService.Application.Interfaces;
using AlertService.Application.UseCases; 
using AlertService.Infrastructure.Persistence;
using AlertService.Infrastructure.Repositories;
using AlertService.Infrastructure.Messaging;
using AlertService.Infrastructure.Messaging.Consumers;
using SmartOpsAz.IntegrationEvents.Events;

namespace AlertService.Infrastructure;

/// <summary>
/// Dependency injection extension methods for AlertService infrastructure.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds infrastructure services to the service collection.
    /// </summary>
    public static IServiceCollection AddAlertInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        var dbConnectionString = configuration.GetConnectionString("AlertDatabase")
            ?? throw new InvalidOperationException("ConnectionStrings:AlertDatabase is not configured.");

        services.AddDbContext<AlertDbContext>(options =>
            options.UseNpgsql(dbConnectionString));

        // Repositories
        services.AddScoped<IAlertRepository, AlertRepository>();
        services.AddScoped<IAlertRuleRepository, AlertRuleRepository>();

        // MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<AcknowledgeAlertHandler>());

        // MassTransit / RabbitMQ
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

                // Add consumers for incoming events
                x.AddConsumer<DeviceOfflineConsumer>();
                x.AddConsumer<DeviceRecoveredConsumer>();
                x.AddConsumer<TemperatureAlertConsumer>();
                x.AddConsumer<SecurityIncidentConsumer>();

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

        // Event Publisher - conditional based on RabbitMQ configuration
        if (rabbitMQEnabled)
        {
            services.AddScoped<IEventPublisher, RabbitMQEventPublisher>();
        }
        else
        {
            services.AddScoped<IEventPublisher, NoOpEventPublisher>();
        }

        // Health checks
        services.AddHealthChecks().AddDbContextCheck<AlertDbContext>();

        return services;
    }
}