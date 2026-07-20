using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiApp.Application.Features.Auth.Commands.Login;
using MiApp.Application.Features.Auth.Commands.MakeAdmin;
using MiApp.Application.Features.Auth.Commands.Register;

namespace MiApp.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator) => _mediator = mediator;

    /// <summary>Inicia sesión y devuelve un token JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginCommand cmd, CancellationToken ct)
    {
        var result = await _mediator.Send(cmd, ct);

        if (result is null)
            return Unauthorized(new { message = "Credenciales incorrectas" });

        return Ok(new { token = result.Token });
    }

    /// <summary>Registra un nuevo usuario (siempre con rol User) y devuelve un token JWT.</summary>
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterCommand cmd, CancellationToken ct)
    {
        var result = await _mediator.Send(cmd, ct);
        return StatusCode(StatusCodes.Status201Created, new { token = result.Token });
    }

    /// <summary>Promueve un usuario a Admin. Solo puede hacerlo otro Admin.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost("make-admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MakeAdmin(
        [FromBody] MakeAdminCommand cmd, CancellationToken ct)
    {
        var result = await _mediator.Send(cmd, ct);
        return Ok(new { message = $"{result.Email} ahora es {result.Role}." });
    }
}
