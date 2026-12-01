using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OmniReserve.Application.Rooms.Commands.CreateRoom;
using OmniReserve.Application.Rooms.Queries.GetAllRooms;
using OmniReserve.Application.Rooms.Queries.GetRoomById;
using OmniReserve.Domain.Constants;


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

    /// <summary>
    /// Obtiene la lista completa de habitaciones del hotel.
    /// </summary>
    /// <returns>Una lista de habitaciones disponibles u ocupadas.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<RoomResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GetRooms()
    {
        var rooms = await _sender.Send(new GetAllRoomsQuery());

        // Se expone el DTO, no la entidad de dominio
        var response = rooms
            .Select(r => new RoomResponseDto(r.Id, r.RoomNumber, r.Type.ToString(), r.PricePerNight, r.IsAvailable))
            .ToList();

        return Ok(response);
    }

    /// <summary>
    /// Registra una nueva habitación en el sistema.
    /// </summary>
    /// <param name="command">Estructura de datos JSON con el Número, Tipo y Precio.</param>
    /// <returns>El identificador único de la habitación recién creada.</returns>
    /// <remarks>
    /// Ejemplo de cuerpo (body):
    /// 
    ///     POST /api/rooms
    ///     {
    ///        "roomNumber": "202",
    ///        "type": 2,
    ///        "pricePerNight": 250.0
    ///     }
    ///     
    /// </remarks>
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomCommand command)
    {
        // Se envía el objeto a MediatR, este buscará a su Handler
        var roomId = await _sender.Send(command);

        // HTTP 201 Created con el header Location apuntando a GET api/rooms/{id}
        return CreatedAtAction(nameof(GetRoom), new { id = roomId }, roomId);
    }

    /// <summary>
    /// Obtiene una habitación por su identificador.
    /// </summary>
    /// <param name="id">Identificador único de la habitación.</param>
    /// <returns>Los datos de la habitación solicitada.</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(RoomResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GetRoom(Guid id)
    {
        // Se debe instanciar explícitamente el Query llenando sus propiedades
        var query = new GetRoomByIdQuery { RoomId = id };
        
        var result = await _sender.Send(query);
        
        return Ok(result);
    }

}