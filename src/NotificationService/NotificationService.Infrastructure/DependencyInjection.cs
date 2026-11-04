using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MassTransit;
using NotificationService.Application.Interfaces;
using NotificationService.Application.UseCases;
using NotificationService.Application.Consumers;
using NotificationService.Infrastructure.Persistence;
using NotificationService.Infrastructure.Repositories;
using NotificationService.Infrastructure.Messaging;
using NotificationService.Infrastructure.Senders;
using SmartOpsAz.IntegrationEvents.Events;
using NotificationService.Infrastructure.Workers;
using Microsoft.Extensions.Diagnostics.HealthChecks; 
using NotificationService.Infrastructure.EmailProviders;

namespace NotificationService.Infrastructure;

/// <summary>
/// Dependency injection extension methods for NotificationService infrastructure.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds infrastructure services to the service collection.
    /// </summary>
    public static IServiceCollection AddNotificationInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        var dbConnectionString = configuration.GetConnectionString("NotificationDatabase")
            ?? throw new InvalidOperationException("ConnectionStrings:NotificationDatabase is not configured.");

        services.AddDbContext<NotificationDbContext>(options =>
            options.UseNpgsql(dbConnectionString));

        // Repositories
        services.AddScoped<INotificationRepository, NotificationRepository>();

        // Notification Senders (simulated for Phase 1)
        services.AddScoped<IEmailSender, SimulatedEmailSender>();
        services.AddScoped<ITeamsSender, SimulatedTeamsSender>();

        // MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<ProcessAlertNotificationHandler>());

        // MassTransit / RabbitMQ
        var rabbitMQEnabled = configuration.GetValue<bool>("RabbitMQ:Enabled", true);
        if (rabbitMQEnabled)
        {
            services.AddMassTransit(x =>
            {
                var rabbitHost = configuration.GetValue<string>("RabbitMQ:Host") ?? "localhost";
                var rabbitPort = configuration.GetValue<ushort>("RabbitMQ:Port", 5672);
                var rabbitUser = configuration.GetValue<string>("RabbitMQ:Username") ?? "guest";
                var rabbitPassword = configuration.GetValue<string>("RabbitMQ:Password") ?? "guest";
                var rabbitVhost = configuration.GetValue<string>("RabbitMQ:VirtualHost") ?? "/";

                // Add consumers for incoming events
                x.AddConsumer<AlertRaisedConsumer>();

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

                    // In-memory outbox for reliable publishing
                    cfg.UseInMemoryOutbox();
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

        // Notification Delivery Worker Service
        services.AddHostedService<NotificationDeliveryWorker>();

        // Health checks
        services.AddHealthChecks()
            .AddDbContextCheck<NotificationDbContext>();

        // Register email provider as singleton
        services.AddSingleton<IEmailProvider, SimulatedEmailProvider>();

        return services;
    }
}
