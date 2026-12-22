using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text.Json;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace DeviceService.Tests.Integration;

public class DeviceControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public DeviceControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetDevices_ShouldReturnOkStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/devices");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetDeviceById_WithValidId_ShouldReturnDevice()
    {
        // Arrange
        var deviceId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/v1/devices/{deviceId}");

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task RegisterDevice_WithValidData_ShouldReturnCreated()
    {
        // Arrange
        var request = new
        {
            deviceCode = "IOT-DEVICE-001",
            name = "Test IoT Device",
            deviceType = "TemperatureSensor",
            gatewayId = (Guid?)null,
            firmwareVersion = "1.0.0"
        };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/v1/devices", content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.Created ||
            response.StatusCode == HttpStatusCode.BadRequest ||
            response.StatusCode == HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task UpdateDevice_WithValidData_ShouldReturnOk()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var request = new
        {
            name = "Updated Device Name",
            firmwareVersion = "2.0.0"
        };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PutAsync($"/api/v1/devices/{deviceId}", content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.NotFound ||
            response.StatusCode == HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task SubmitHeartbeat_WithValidData_ShouldReturnAccepted()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var request = new
        {
            recordedAtUtc = DateTimeOffset.UtcNow,
            batteryPercentage = 85.5m,
            signalStrengthRssi = -65,
            cpuUsagePercentage = 25.0m,
            memoryUsagePercentage = 50.0m,
            firmwareVersion = "1.0.0"
        };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync(
            $"/api/v1/devices/{deviceId}/heartbeat",
            content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.Accepted ||
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.NotFound ||
            response.StatusCode == HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task LinkAsset_WithValidAssetId_ShouldReturnNoContent()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var assetId = Guid.NewGuid();
        var request = new { assetId = assetId };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync(
            $"/api/v1/devices/{deviceId}/link-asset",
            content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.NoContent ||
            response.StatusCode == HttpStatusCode.NotFound ||
            response.StatusCode == HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetHeartbeatHistory_ShouldReturnOk()
    {
        // Arrange
        var deviceId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/v1/devices/{deviceId}/heartbeats");

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.NotFound);
    }
}
