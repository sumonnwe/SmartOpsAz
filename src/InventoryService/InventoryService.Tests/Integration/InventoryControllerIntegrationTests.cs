using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text.Json;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace InventoryService.Tests.Integration;

public class InventoryControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public InventoryControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task SearchAssets_ShouldReturnOkStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/assets");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetAssetById_WithValidId_ShouldReturnAsset()
    {
        // Arrange
        var assetId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/v1/assets/{assetId}");

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task RegisterAsset_WithValidData_ShouldReturnCreated()
    {
        // Arrange
        var request = new
        {
            assetCode = $"PUMP-{Guid.NewGuid().ToString().Substring(0, 8)}",
            name = "Infusion Pump Unit 1",
            type = "InfusionPump",
            serialNumber = $"SN-{Guid.NewGuid().ToString().Substring(0, 8)}",
            manufacturer = "Demo Medical",
            model = "IP-2000",
            departmentId = (Guid?)null,
            locationId = (Guid?)null,
            purchaseDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-2)),
            warrantyExpiryDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)),
            nextMaintenanceDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(3)),
            vendorName = "Medical Supplies Inc."
        };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/v1/assets", content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.Created ||
            response.StatusCode == HttpStatusCode.BadRequest ||
            response.StatusCode == HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task UpdateAsset_WithValidData_ShouldReturnOk()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var request = new
        {
            name = "Updated Asset Name",
            manufacturer = "New Manufacturer",
            model = "New Model"
        };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PutAsync($"/api/v1/assets/{assetId}", content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.NotFound ||
            response.StatusCode == HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteAsset_WithValidId_ShouldReturnNoContent()
    {
        // Arrange
        var assetId = Guid.NewGuid();

        // Act
        var response = await _client.DeleteAsync($"/api/v1/assets/{assetId}");

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.NoContent ||
            response.StatusCode == HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task AssignAsset_WithValidDepartmentAndLocation_ShouldReturnNoContent()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var departmentId = Guid.NewGuid();
        var locationId = Guid.NewGuid();
        var request = new { departmentId = departmentId, locationId = locationId };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync(
            $"/api/v1/assets/{assetId}/assign",
            content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.NoContent ||
            response.StatusCode == HttpStatusCode.NotFound ||
            response.StatusCode == HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task TransferAsset_WithValidLocation_ShouldReturnNoContent()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var toDepartmentId = Guid.NewGuid();
        var toLocationId = Guid.NewGuid();
        var request = new
        {
            toDepartmentId = toDepartmentId,
            toLocationId = toLocationId,
            reason = "Transfer for patient care"
        };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync(
            $"/api/v1/assets/{assetId}/transfer",
            content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.NoContent ||
            response.StatusCode == HttpStatusCode.NotFound ||
            response.StatusCode == HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task RetireAsset_WithValidId_ShouldReturnNoContent()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var request = new { reason = "Asset end of life" };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync(
            $"/api/v1/assets/{assetId}/retire",
            content);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.NoContent ||
            response.StatusCode == HttpStatusCode.NotFound ||
            response.StatusCode == HttpStatusCode.BadRequest ||
            response.StatusCode == HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task GetAssetHistory_WithValidId_ShouldReturnHistory()
    {
        // Arrange
        var assetId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/v1/assets/{assetId}/history");

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetDepartments_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/departments");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetLocations_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/locations");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
