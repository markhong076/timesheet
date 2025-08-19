using Microsoft.AspNetCore.Mvc;
using Timesheet.Application.Services.Interfaces;
using Timesheet.Application.Transport;

namespace Timesheet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _svc;
    public UsersController(IUserService svc) => _svc = svc;

    [HttpPost]
    public async Task<ActionResult<UserResponse>> Create(CreateUserRequest req, CancellationToken ct)
    {
        try
        {
            var user = await _svc.CreateAsync(req, ct);
            return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
        }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserResponse>> Get(Guid id, CancellationToken ct)
    {
        var user = await _svc.GetAsync(id, ct);
        return user is null ? NotFound() : Ok(user);
    }
}
