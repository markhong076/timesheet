using Microsoft.AspNetCore.Mvc;
using Timesheet.Application.Services.Interfaces;
using Timesheet.Application.Transport;

namespace Timesheet.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] SignInRequest req, CancellationToken ct)
    {
        try { return Ok(await _auth.SignInAsync(req, ct)); }
        catch (UnauthorizedAccessException) { return Unauthorized(); }
    }
}