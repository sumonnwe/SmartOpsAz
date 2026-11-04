using Docker.DotNet;
using Docker.DotNet.Models;
using Microsoft.Extensions.Configuration;
using System.Diagnostics;

namespace SmartOpsAz.IntegrationTests.Fixtures;

/// <summary>
/// Fixture for managing Docker containers and services for integration tests.
/// </summary>
public sealed class ServiceFixture : IAsyncLifetime
{
    private readonly DockerClient _dockerClient;
    private readonly IConfiguration _configuration;
    private readonly Dictionary<string, string> _containerIds = new();
    private bool _disposed;

    public ServiceFixture()
    {
        _dockerClient = new DockerClientConfiguration(new Uri("unix:///var/run/docker.sock"))
            .CreateClient();

        _configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .AddEnvironmentVariables()
            .Build();
    }

    public string GetServiceUrl(string serviceName) => serviceName switch
    {
        "identity" => "http://localhost:5101",
        "inventory" => "http://localhost:5102",
        "device" => "http://localhost:5103",
        "dashboard" => "http://localhost:5104",
        "environment" => "http://localhost:5107",
        "alert" => "http://localhost:5108",
        "notification" => "http://localhost:5105",
        _ => throw new ArgumentException($"Unknown service: {serviceName}")
    };
        
    public string GetDatabaseConnectionString(string serviceName) => serviceName switch
    {
        "identity" => "Host=localhost;Port=5431;Username=postgres;Password=postgres;Database=identitydb;",
        "inventory" => "Host=localhost;Port=5434;Username=postgres;Password=postgres;Database=inventorydb;",
        "device" => "Host=localhost;Port=5433;Username=postgres;Password=postgres;Database=devicedb;",
        "environment" => "Host=localhost;Port=5437;Username=postgres;Password=postgres;Database=environmentdb;",
        "alert" => "Host=localhost;Port=5438;Username=postgres;Password=postgres;Database=alertdb;",
        "notification" => "Host=localhost;Port=5435;Username=postgres;Password=postgres;Database=notificationdb;",
        _ => throw new ArgumentException($"Unknown service: {serviceName}")
    };

    public async Task InitializeAsync()
    {
        // Verify Docker daemon is accessible
        try
        {
            await _dockerClient.Ping();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Docker daemon is not accessible. Ensure Docker is running.", ex);
        }

        // Containers should already be running via docker-compose
        // This fixture just provides convenient access to connection strings and URLs
    }

    public async Task DisposeAsync()
    {
        if (_disposed) return;

        _dockerClient?.Dispose();
        _disposed = true;
        await Task.CompletedTask;
    }
}