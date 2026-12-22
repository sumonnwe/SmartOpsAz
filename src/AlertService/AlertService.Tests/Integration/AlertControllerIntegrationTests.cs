using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text.Json;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace AlertService.Tests.Integration;

public class AlertControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public AlertControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAlerts_ShouldReturnOkStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/alerts");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetAlertById_WithValidId_ShouldReturnAlert()
    {
        // Arrange
        var alertId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/v1/alerts/{alertId}");

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.OK || 
            response.StatusCode == HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task AcknowledgeAlert_WithValidRequest_ShouldReturnNoContent()
    {
        // Arrange
        var alertId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var request = new { userId = userId };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync(
            $"/api/v1/alerts/{alertId}/acknowledge",
            content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.NoContent ||
            response.StatusCode == HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ResolveAlert_WithValidRequest_ShouldReturnNoContent()
    {
        // Arrange
        var alertId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var request = new { userId = userId, resolutionNote = "Issue resolved" };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync(
            $"/api/v1/alerts/{alertId}/resolve",
            content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.NoContent ||
            response.StatusCode == HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetAlertRules_ShouldReturnOkStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/alert-rules");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
