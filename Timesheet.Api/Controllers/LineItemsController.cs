using Microsoft.AspNetCore.Mvc;
using Timesheet.Application.Services.Interfaces;
using Timesheet.Application.Transport;

namespace Timesheet.Api.Controllers;

[ApiController]
[Route("api/timesheets/{timesheetId:guid}/items")]
[Consumes("application/json")]
[Produces("application/json")]
public class LineItemsController : ControllerBase
{
    private readonly ITimesheetService _svc;
    public LineItemsController(ITimesheetService svc) => _svc = svc;

    /// <summary>List all line items for a timesheet.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<LineItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<LineItemResponse>>> List(Guid timesheetId, CancellationToken ct)
    {
        var ts = await _svc.GetAsync(timesheetId, includeItems: true, ct);
        if (ts is null) return NotFound("Timesheet not found.");
        return Ok(ts.Items ?? new List<LineItemResponse>());
    }

    /// <summary>Get a single line item.</summary>
    [HttpGet("{itemId:guid}")]
    [ProducesResponseType(typeof(LineItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LineItemResponse>> Get(Guid timesheetId, Guid itemId, CancellationToken ct)
    {
        var ts = await _svc.GetAsync(timesheetId, includeItems: true, ct);
        if (ts is null) return NotFound("Timesheet not found.");
        var item = ts.Items?.FirstOrDefault(i => i.Id == itemId);
        return item is null ? NotFound() : Ok(item);
    }

    /// <summary>Add a new line item (date + minutes + notes).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(LineItemResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LineItemResponse>> Create(
        Guid timesheetId,
        [FromBody] CreateLineItemRequest req,
        CancellationToken ct)
    {
        if (req.Minutes <= 0 || req.Minutes > 24 * 60)
            return BadRequest("Minutes must be between 1 and 1440.");

        try
        {
            var li = await _svc.AddItemAsync(timesheetId, req, ct);
            return CreatedAtAction(nameof(Get), new { timesheetId, itemId = li.Id }, li);
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Timesheet not found.");
        }
    }

    /// <summary>Update a line item.</summary>
    [HttpPut("{itemId:guid}")]
    [ProducesResponseType(typeof(LineItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LineItemResponse>> Update(
        Guid timesheetId,
        Guid itemId,
        [FromBody] UpdateLineItemRequest req,
        CancellationToken ct)
    {
        if (req.Minutes <= 0 || req.Minutes > 24 * 60)
            return BadRequest("Minutes must be between 1 and 1440.");

        var li = await _svc.UpdateItemAsync(timesheetId, itemId, req, ct);
        return li is null ? NotFound() : Ok(li);
    }

    /// <summary>Delete a line item.</summary>
    [HttpDelete("{itemId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid timesheetId, Guid itemId, CancellationToken ct)
    {
        var ok = await _svc.DeleteItemAsync(timesheetId, itemId, ct);
        return ok ? NoContent() : NotFound();
    }
}
