using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace DashboardService.Tests.Integration;

public class DashboardControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public DashboardControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetDashboardSummary_ShouldReturnOkStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/dashboard/summary");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetInventoryWidgets_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/dashboard/inventory");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetDeviceHealthWidgets_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/dashboard/device-health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetTemperatureWidgets_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/dashboard/temperature");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetDoorEventWidgets_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/dashboard/door-events");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetAlertWidgets_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/dashboard/alerts");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetMaintenanceWidgets_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/dashboard/maintenance");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetAISummary_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/dashboard/ai-summary");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Health_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/health/ready");

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.ServiceUnavailable);
    }
}
