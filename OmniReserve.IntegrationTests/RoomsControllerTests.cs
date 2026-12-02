using System.Net;
using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;
using OmniReserve.Domain.ValueObjects;
using Xunit;

namespace OmniReserve.IntegrationTests;

public class RoomsControllerTests
{
    [Fact]
    public async Task CreateRoom_ReturnsCreatedResponse()
    {
        // 1. Arrange
        var factory = new OmniReserveWebApplicationFactory();
        var client = factory.CreateClient();
        using (var scope = factory.Services.CreateScope())
        {
            var jwtProvider = scope.ServiceProvider.GetRequiredService<IJwtProvider>();
            var admin = new User("Admin", new EmailAddress("admin@omnireserve.test"), "test-hash");
            admin.PromoteToAdmin();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtProvider.Generate(admin));
        }

        // Construir el Request DTO coincidiendo con CreateRoomCommand (Día 04/05)
        var newRoom = new 
        { 
            RoomNumber = "999", 
            Type = 2, // RoomType.Suite
            PricePerNight = 500m 
        };

        var content = new StringContent(
            JsonSerializer.Serialize(newRoom),
            Encoding.UTF8,
            "application/json"
        );

        // 2. Act
        // Enviamos el POST para guardar en base de datos
        var response = await client.PostAsync("/api/rooms", content);

        // 3. Assert
        // Validamos que el servidor haya respondido con un 201 Created
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        // (Opcional) Validar que el header Location exista para HATEOAS
        Assert.NotNull(response.Headers.Location);
    }
}
