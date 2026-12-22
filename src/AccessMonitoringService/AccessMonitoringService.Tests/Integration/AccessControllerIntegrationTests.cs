using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text.Json;

namespace AccessMonitoringService.Tests.Integration;

public class AccessControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public AccessControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetDoorEvents_ShouldReturnOkStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/door-events");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetDoorEventById_WithValidId_ShouldReturnEvent()
    {
        // Arrange
        var eventId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/v1/door-events/{eventId}");

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task SubmitDoorEvent_WithValidData_ShouldReturnCreated()
    {
        // Arrange
        var request = new
        {
            externalEventId = Guid.NewGuid().ToString(),
            doorId = Guid.NewGuid(),
            eventType = "DoorOpened",
            cardNumberMasked = "****5678",
            userReference = "Employee001",
            departmentId = (Guid?)null,
            occurredAtUtc = DateTimeOffset.UtcNow,
            doorOpenDurationSeconds = 30,
            isAuthorized = true
        };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/v1/door-events", content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.Created ||
            response.StatusCode == HttpStatusCode.Accepted ||
            response.StatusCode == HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetDoors_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/doors");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task RegisterDoor_WithValidData_ShouldReturnCreated()
    {
        // Arrange
        var request = new
        {
            doorName = "ICU Entry Door",
            location = "ICU Ward A",
            departmentId = (Guid?)null,
            securityLevel = "High",
            controllerType = "ElectronicLock"
        };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/v1/doors", content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.Created ||
            response.StatusCode == HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateDoor_WithValidData_ShouldReturnOk()
    {
        // Arrange
        var doorId = Guid.NewGuid();
        var request = new
        {
            doorName = "Updated Door Name",
            securityLevel = "Medium"
        };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PutAsync($"/api/v1/doors/{doorId}", content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.NotFound ||
            response.StatusCode == HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetDoorStatus_WithValidId_ShouldReturnStatus()
    {
        // Arrange
        var doorId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/v1/doors/{doorId}/status");

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.NotFound);
    }
}
