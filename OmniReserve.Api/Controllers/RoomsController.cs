using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OmniReserve.Application.Rooms.Commands.CreateRoom;
using OmniReserve.Application.Rooms.Queries.GetRoomById;


namespace OmniReserve.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("GlobalLimit")]
public class RoomsController : ControllerBase
{
    private readonly ISender _sender;

    public RoomsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomCommand command)
    {
        // Se envía el objeto a MediatR, este buscará a su Handler
        var roomId = await _sender.Send(command);

        // Se retorna HTTP 200 OK incluyendo la data en formato JSON automáticamente
        return Ok(roomId);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetRoom(Guid id)
    {
        // Se debe instanciar explícitamente el Query llenando sus propiedades
        var query = new GetRoomByIdQuery { RoomId = id };
        
        var result = await _sender.Send(query);
        
        return Ok(result);
    }

}