using MediatR;
using Microsoft.Extensions.DependencyInjection;
using AccessMonitoringService.Application.AccessLogs.RecordDoorAccess;

namespace AccessMonitoringService.Application;

/// <summary>
/// Dependency injection configuration for AccessMonitoringService Application layer.
/// Registers MediatR handlers and validators.
/// </summary>
public static class DependencyInjectionExtensions
{
    /// <summary>
    /// Adds application services to the dependency injection container.
    /// </summary>
    /// <param name="services">The service collection to register services in.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register MediatR handlers from this assembly using RecordDoorAccessHandler as a type marker
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<RecordDoorAccessHandler>());

        return services;
    }
}
