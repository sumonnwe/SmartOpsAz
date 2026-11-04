using Xunit;
using System.Net;

namespace SmartOpsAz.IntegrationTests.HealthChecks;

/// <summary>
/// Integration tests verifying all services are healthy and responding.
/// </summary>
[Collection("Service Collection")]
public class ServiceHealthTests : IAsyncLifetime
{
    private readonly HttpClient _httpClient;
    private readonly Dictionary<string, string> _serviceUrls;

    public ServiceHealthTests()
    {
        _httpClient = new HttpClient();
        _serviceUrls = new Dictionary<string, string>
        {
            { "Identity", "http://localhost:5101/health/live" },
            { "Inventory", "http://localhost:5102/health/live" },
            { "Device", "http://localhost:5103/health/live" },
            { "Dashboard", "http://localhost:5104/health/live" },
            { "Environment", "http://localhost:5107/health/live" },
            { "Alert", "http://localhost:5108/health/live" },
            { "Notification", "http://localhost:5105/health/live" }
        };
    }

    public async Task InitializeAsync()
    {
        // Wait for services to be ready (up to 2 minutes)
        var timeout = TimeSpan.FromMinutes(2);
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        while (stopwatch.Elapsed < timeout)
        {
            var allHealthy = await CheckAllServicesAsync();
            if (allHealthy)
                return;

            await Task.Delay(1000);
        }

        throw new InvalidOperationException("Services did not become healthy within timeout period");
    }

    public Task DisposeAsync()
    {
        _httpClient?.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task IdentityService_HealthEndpoint_ReturnsOk()
    {
        var response = await _httpClient.GetAsync(_serviceUrls["Identity"]);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task InventoryService_HealthEndpoint_ReturnsOk()
    {
        var response = await _httpClient.GetAsync(_serviceUrls["Inventory"]);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task DeviceService_HealthEndpoint_ReturnsOk()
    {
        var response = await _httpClient.GetAsync(_serviceUrls["Device"]);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task DashboardService_HealthEndpoint_ReturnsOk()
    {
        var response = await _httpClient.GetAsync(_serviceUrls["Dashboard"]);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task EnvironmentService_HealthEndpoint_ReturnsOk()
    {
        var response = await _httpClient.GetAsync(_serviceUrls["Environment"]);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task AlertService_HealthEndpoint_ReturnsOk()
    {
        var response = await _httpClient.GetAsync(_serviceUrls["Alert"]);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task NotificationService_HealthEndpoint_ReturnsOk()
    {
        var response = await _httpClient.GetAsync(_serviceUrls["Notification"]);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task<bool> CheckAllServicesAsync()
    {
        foreach (var (serviceName, url) in _serviceUrls)
        {
            try
            {
                var response = await _httpClient.GetAsync(url);
                if (response.StatusCode != HttpStatusCode.OK)
                    return false;
            }
            catch
            {
                return false;
            }
        }

        return true;
    }
}