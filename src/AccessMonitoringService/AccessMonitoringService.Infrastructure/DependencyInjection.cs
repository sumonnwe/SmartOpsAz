using AccessMonitoringService.Application.Interfaces;
using AccessMonitoringService.Infrastructure.Repositories;
using AccessMonitoringService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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

        return services;
    }
}
