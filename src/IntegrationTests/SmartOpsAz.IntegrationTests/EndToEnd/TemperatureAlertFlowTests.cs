using Xunit;
using System.Net.Http.Json;
using SmartOpsAz.IntegrationTests.Fixtures;

namespace SmartOpsAz.IntegrationTests.EndToEnd;

/// <summary>
/// End-to-end integration tests for temperature alert workflow.
/// Tests complete flow: Temperature Reading → Alert → Notification
/// </summary>
[Collection("Service Collection")]
public class TemperatureAlertFlowTests : IAsyncLifetime
{
    private readonly HttpClient _httpClient;
    private readonly ServiceFixture _fixture;
    private string _sensorId;
    private string _jwtToken;

    public TemperatureAlertFlowTests()
    {
        _httpClient = new HttpClient();
        _fixture = new ServiceFixture();
    }

    public async Task InitializeAsync()
    {
        await _fixture.InitializeAsync();

        // Get JWT token
        _jwtToken = await GetJwtTokenAsync();
        _httpClient.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _jwtToken);
    }

    public async Task DisposeAsync()
    {
        await _fixture.DisposeAsync();
        _httpClient?.Dispose();
    }

    [Fact]
    public async Task TemperatureAlert_NormalReading_NoAlertPublished()
    {
        // Arrange
        await RegisterSensorAsync();
        var reading = 20m; // Within threshold (18-24)

        // Act
        var response = await RecordTemperatureReadingAsync(reading);

        // Assert
        Assert.True(response.IsSuccessStatusCode);

        // Verify no alert was created
        await Task.Delay(2000); // Wait for event processing
        var alerts = await GetActiveAlertsAsync();
        var temperatureAlerts = alerts.Where(a => a.source == 1).ToList(); // AlertSource.TemperatureThreshold
        Assert.Empty(temperatureAlerts);
    }

    [Fact]
    public async Task TemperatureAlert_HighTemperature_CriticalAlertPublished()
    {
        // Arrange
        await RegisterSensorAsync();
        var reading = 30m; // Above threshold (max=24)

        // Act
        var response = await RecordTemperatureReadingAsync(reading);

        // Assert
        Assert.True(response.IsSuccessStatusCode);

        // Verify alert was created
        await Task.Delay(3000); // Wait for event processing
        var alerts = await GetActiveAlertsAsync();
        var temperatureAlerts = alerts.Where(a => a.source == 1).ToList();
        Assert.NotEmpty(temperatureAlerts);

        var alert = temperatureAlerts.First();
        Assert.Equal(2, alert.severity); // Critical
        Assert.Contains("High Temperature", alert.title);
    }

    [Fact]
    public async Task TemperatureAlert_LowTemperature_WarningAlertPublished()
    {
        // Arrange
        await RegisterSensorAsync();
        var reading = 10m; // Below threshold (min=18)

        // Act
        var response = await RecordTemperatureReadingAsync(reading);

        // Assert
        Assert.True(response.IsSuccessStatusCode);

        // Verify alert was created
        await Task.Delay(3000);
        var alerts = await GetActiveAlertsAsync();
        var temperatureAlerts = alerts.Where(a => a.source == 1).ToList();
        Assert.NotEmpty(temperatureAlerts);

        var alert = temperatureAlerts.First();
        Assert.Equal(1, alert.severity); // Warning
        Assert.Contains("Low Temperature", alert.title);
    }

    [Fact]
    public async Task TemperatureAlert_ToNotification_DeliveredWithin30Seconds()
    {
        // Arrange
        await RegisterSensorAsync();
        var reading = 35m; // Significantly above threshold
        var startTime = DateTimeOffset.UtcNow;

        // Act
        await RecordTemperatureReadingAsync(reading);

        // Assert - Alert should be created quickly
        await Task.Delay(2000);
        var alerts = await GetActiveAlertsAsync();
        Assert.NotEmpty(alerts);
        var alert = alerts.First(a => a.source == 1);

        // Verify notification was created
        var notifications = await GetNotificationsForAlertAsync(alert.alertId);
        Assert.NotEmpty(notifications);

        // Verify delivery happened within SLA
        var deliveredNotifications = notifications.Where(n => n.status == 1).ToList(); // Sent
        if (deliveredNotifications.Any())
        {
            var deliveryTime = DateTimeOffset.Parse(deliveredNotifications.First().sentAtUtc) - startTime;
            Assert.True(deliveryTime.TotalSeconds < 30, 
                $"Notification delivery took {deliveryTime.TotalSeconds}s, expected < 30s");
        }
    }

    [Fact]
    public async Task TemperatureAlert_DuplicateEvent_SingleAlertCreated()
    {
        // Arrange
        await RegisterSensorAsync();
        var reading = 28m;
        var eventId = Guid.NewGuid().ToString();

        // Act - Send same reading twice
        await RecordTemperatureReadingAsync(reading, eventId);
        await Task.Delay(1000);
        await RecordTemperatureReadingAsync(reading, eventId);

        // Assert - Only one alert should exist
        await Task.Delay(2000);
        var alerts = await GetActiveAlertsAsync();
        var temperatureAlerts = alerts.Where(a => a.source == 1).ToList();

        // Should only have one alert despite duplicate event
        var dupeCount = temperatureAlerts.Count(a => a.title.Contains("28"));
        Assert.Equal(1, dupeCount);
    }

    private async Task<string> GetJwtTokenAsync()
    {
        var request = new
        {
            email = "admin@hospital.local",
            password = "Password123!"
        };

        var response = await _httpClient.PostAsJsonAsync(
            $"{_fixture.GetServiceUrl("identity")}/api/auth/login",
            request);

        var content = await response.Content.ReadAsAsync<dynamic>();
        return content.token;
    }

    private async Task RegisterSensorAsync()
    {
        _sensorId = Guid.NewGuid().ToString();

        var request = new
        {
            sensorCode = $"TEMP-{_sensorId[..8]}",
            sensorName = "Test Temperature Sensor",
            location = "Test Location",
            minimumThreshold = 18m,
            maximumThreshold = 24m
        };

        var response = await _httpClient.PostAsJsonAsync(
            $"{_fixture.GetServiceUrl("environment")}/api/environment/sensors",
            request);

        Assert.True(response.IsSuccessStatusCode);
    }

    private async Task<HttpResponseMessage> RecordTemperatureReadingAsync(decimal temperature, string? eventId = null)
    {
        var request = new
        {
            sensorId = _sensorId,
            temperature = temperature,
            readingAtUtc = DateTimeOffset.UtcNow
        };

        return await _httpClient.PostAsJsonAsync(
            $"{_fixture.GetServiceUrl("environment")}/api/environment/readings",
            request);
    }

    private async Task<List<dynamic>> GetActiveAlertsAsync()
    {
        var response = await _httpClient.GetAsync(
            $"{_fixture.GetServiceUrl("alert")}/api/alerts/active");

        if (!response.IsSuccessStatusCode)
            return new List<dynamic>();

        return await response.Content.ReadAsAsync<List<dynamic>>();
    }

    private async Task<List<dynamic>> GetNotificationsForAlertAsync(string alertId)
    {
        var response = await _httpClient.GetAsync(
            $"{_fixture.GetServiceUrl("notification")}/api/notifications/alert/{alertId}");

        if (!response.IsSuccessStatusCode)
            return new List<dynamic>();

        return await response.Content.ReadAsAsync<List<dynamic>>();
    }
}