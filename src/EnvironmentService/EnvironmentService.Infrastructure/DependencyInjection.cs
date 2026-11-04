using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MassTransit;
using EnvironmentService.Application.Interfaces;
using EnvironmentService.Infrastructure.Persistence;
using EnvironmentService.Infrastructure.Repositories;
using EnvironmentService.Infrastructure.Messaging;
using Microsoft.Extensions.Diagnostics.HealthChecks; 

namespace EnvironmentService.Infrastructure;

/// <summary>
/// Dependency injection extension methods for EnvironmentService infrastructure.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds infrastructure services to the service collection.
    /// </summary>
    public static IServiceCollection AddEnvironmentInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        var dbConnectionString = configuration.GetConnectionString("EnvironmentDatabase")
            ?? throw new InvalidOperationException("ConnectionStrings:EnvironmentDatabase is not configured.");

        services.AddDbContext<EnvironmentDbContext>(options =>
            options.UseNpgsql(dbConnectionString));

        // Repositories
        services.AddScoped<ITemperatureSensorRepository, TemperatureSensorRepository>(); 
        services.AddScoped<IExcursionRepository, ExcursionRepository>();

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

        // Health checks
        services.AddHealthChecks().AddDbContextCheck<EnvironmentDbContext>();

        return services;
    }
}