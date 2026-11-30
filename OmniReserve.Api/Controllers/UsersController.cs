using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OmniReserve.Application.Users.Commands.LoginUser;

namespace OmniReserve.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ISender _sender;

    public UsersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("login")]
    [EnableRateLimiting("AuthLimit")] // El escudo táctico
    public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
    {
        var token = await _sender.Send(command);
        return Ok(new { Token = token });
    }
}