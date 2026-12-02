using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OmniReserve.Application.Users.Commands.CreateUser;
using OmniReserve.Application.Users.Commands.LoginUser;

namespace OmniReserve.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("GlobalLimit")]
public sealed class UsersController : ControllerBase
{
    private readonly ISender _sender;

    public UsersController(ISender sender) => _sender = sender;

    [HttpPost("register")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    public async Task<IActionResult> Register([FromBody] CreateUserCommand command)
    {
        var userId = await _sender.Send(command);
        return StatusCode(StatusCodes.Status201Created, userId);
    }

    [HttpPost("login")]
    [EnableRateLimiting("AuthLimit")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
    {
        var token = await _sender.Send(command);
        return Ok(new { token });
    }
}
