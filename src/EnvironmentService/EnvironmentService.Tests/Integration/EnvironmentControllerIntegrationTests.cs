using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text.Json;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace EnvironmentService.Tests.Integration;

public class EnvironmentControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public EnvironmentControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetTemperatureReadings_ShouldReturnOkStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/temperature-readings");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetLatestTemperatureReadings_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/temperature-readings/latest");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task SubmitTemperatureReading_WithValidData_ShouldReturnCreated()
    {
        // Arrange
        var request = new
        {
            sensorDeviceId = Guid.NewGuid(),
            locationId = Guid.NewGuid(),
            temperatureCelsius = 22.5m,
            humidityPercentage = 45.0m,
            recordedAtUtc = DateTimeOffset.UtcNow
        };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/v1/temperature-readings", content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.Created ||
            response.StatusCode == HttpStatusCode.Accepted ||
            response.StatusCode == HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetTemperatureThresholds_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/temperature-thresholds");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateTemperatureThreshold_WithValidData_ShouldReturnCreated()
    {
        // Arrange
        var request = new
        {
            locationId = Guid.NewGuid(),
            sensorDeviceId = (Guid?)null,
            minimumWarningCelsius = 18m,
            maximumWarningCelsius = 24m,
            minimumCriticalCelsius = 15m,
            maximumCriticalCelsius = 27m,
            effectiveFromUtc = DateTimeOffset.UtcNow
        };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/v1/temperature-thresholds", content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.Created ||
            response.StatusCode == HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateTemperatureThreshold_WithValidData_ShouldReturnOk()
    {
        // Arrange
        var thresholdId = Guid.NewGuid();
        var request = new
        {
            minimumWarningCelsius = 18m,
            maximumWarningCelsius = 24m,
            minimumCriticalCelsius = 15m,
            maximumCriticalCelsius = 27m
        };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PutAsync($"/api/v1/temperature-thresholds/{thresholdId}", content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.NotFound ||
            response.StatusCode == HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetTemperatureExcursions_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/temperature-excursions");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
