using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace OmniReserve.IntegrationTests;

public class RoomsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public RoomsControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetRoomById_WhenRoomDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var fakeId = Guid.NewGuid(); // Un ID que es imposible que exista

        // Act
        var response = await _client.GetAsync($"/api/rooms/{fakeId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateRoom_WithInvalidJson_ReturnsBadRequest()
    {
        // Arrange
        // RoomNumber vacío y PricePerNight negativo: no pasan el validador
        var badRequestPayload = new { RoomNumber = "", Type = 0, PricePerNight = -10 };
        var content = new StringContent(
            JsonSerializer.Serialize(badRequestPayload),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/rooms", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}