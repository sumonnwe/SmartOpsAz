//csharp src/InventoryService/InventoryService.Infrastructure/DependencyInjection.cs
using InventoryService.Application.Interfaces;
using InventoryService.Infrastructure.Messaging;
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

        // Register MassTransit and RabbitMQ transport
        services.AddMassTransit(x =>
        {
            x.SetKebabCaseEndpointNameFormatter();

            x.UsingRabbitMq((context, cfg) =>
            {
                var host = configuration["RabbitMQ:Host"] ?? "localhost";
                var username = configuration["RabbitMQ:Username"] ?? "guest";
                var password = configuration["RabbitMQ:Password"] ?? "guest";

                cfg.Host(host, "/", h =>
                {
                    h.Username(username);
                    h.Password(password);
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        // Event publishing
        services.AddScoped<IEventPublisher, RabbitMQEventPublisher>();

        return services;
    }
}