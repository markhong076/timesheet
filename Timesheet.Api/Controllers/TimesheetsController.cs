using Microsoft.AspNetCore.Mvc;
using Timesheet.Application.Services.Interfaces;
using Timesheet.Application.Transport;

namespace Timesheet.Api.Controllers;

[ApiController]
[Route("api/timesheets")] // explicit route so POST /api/timesheets works
[Consumes("application/json")]
[Produces("application/json")]
public class TimesheetsController : ControllerBase
{
    private readonly ITimesheetService _svc;
    public TimesheetsController(ITimesheetService svc) => _svc = svc;

    /// <summary>Create a new timesheet for a user.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(TimesheetResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TimesheetResponse>> Create(
        [FromBody] CreateTimesheetRequest req,
        CancellationToken ct)
    {
        if (req.UserId == Guid.Empty) return BadRequest("UserId is required.");
        if (req.Rate < 0) return BadRequest("Rate must be >= 0.");

        try
        {
            var ts = await _svc.CreateAsync(req, ct);
            return CreatedAtAction(nameof(Get), new { id = ts.Id }, ts);
        }
        catch (KeyNotFoundException)
        {
            return NotFound("User not found");
        }
    }

    /// <summary>Update description/rate of a timesheet.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TimesheetResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TimesheetResponse>> Update(
        Guid id,
        [FromBody] UpdateTimesheetRequest req,
        CancellationToken ct)
    {
        if (req.Rate < 0) return BadRequest("Rate must be >= 0.");
        var ts = await _svc.UpdateAsync(id, req, ct);
        return ts is null ? NotFound() : Ok(ts);
    }

    /// <summary>Get a timesheet, optionally including line items.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TimesheetResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TimesheetResponse>> Get(
        Guid id,
        [FromQuery] bool includeItems = true,
        CancellationToken ct = default)
    {
        var ts = await _svc.GetAsync(id, includeItems, ct);
        return ts is null ? NotFound() : Ok(ts);
    }

    /// <summary>List a user's timesheets (cards with totals).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<TimesheetCardResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<TimesheetCardResponse>>> List(
        [FromQuery] Guid userId,
        CancellationToken ct)
    {
        if (userId == Guid.Empty) return BadRequest("userId query param is required.");
        var list = await _svc.ListByUserAsync(userId, ct);
        return Ok(list);
    }

    // /// <summary>Add a line item to a timesheet.</summary>
    // [HttpPost("{id:guid}/items")]
    // [ProducesResponseType(typeof(LineItemResponse), StatusCodes.Status201Created)]
    // [ProducesResponseType(StatusCodes.Status400BadRequest)]
    // [ProducesResponseType(StatusCodes.Status404NotFound)]
    // public async Task<ActionResult<LineItemResponse>> AddItem(
    //     Guid id,
    //     [FromBody] CreateLineItemRequest req,
    //     CancellationToken ct)
    // {
    //     if (req.Minutes <= 0 || req.Minutes > 24 * 60) return BadRequest("Minutes must be 1..1440.");
    //     var li = await _svc.AddItemAsync(id, req, ct);
    //     return CreatedAtAction(nameof(Get), new { id }, li);
    // }

    /// <summary>Update a line item.</summary>
    // [HttpPut("{id:guid}/items/{itemId:guid}")]
    // [ProducesResponseType(typeof(LineItemResponse), StatusCodes.Status200OK)]
    // [ProducesResponseType(StatusCodes.Status400BadRequest)]
    // [ProducesResponseType(StatusCodes.Status404NotFound)]
    // public async Task<ActionResult<LineItemResponse>> UpdateItem(
    //     Guid id,
    //     Guid itemId,
    //     [FromBody] UpdateLineItemRequest req,
    //     CancellationToken ct)
    // {
    //     if (req.Minutes <= 0 || req.Minutes > 24 * 60) return BadRequest("Minutes must be 1..1440.");
    //     var li = await _svc.UpdateItemAsync(id, itemId, req, ct);
    //     return li is null ? NotFound() : Ok(li);
    // }

    /// <summary>Delete a line item.</summary>
    // [HttpDelete("{id:guid}/items/{itemId:guid}")]
    // [ProducesResponseType(StatusCodes.Status204NoContent)]
    // [ProducesResponseType(StatusCodes.Status404NotFound)]
    // public async Task<IActionResult> DeleteItem(
    //     Guid id,
    //     Guid itemId,
    //     CancellationToken ct)
    // {
    //     var ok = await _svc.DeleteItemAsync(id, itemId, ct);
    //     return ok ? NoContent() : NotFound();
    // }
}
