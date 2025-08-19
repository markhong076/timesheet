using Timesheet.Application.Services.Interfaces;
using Timesheet.Application.Transport;
using Timesheet.Core.Models;
using Timesheet.Infrastructure.Repositories.Interfaces;

namespace Timesheet.Application.Services;
public class TimesheetService : ITimesheetService
{
    private readonly ITimesheetRepository _repo;
    private readonly IUserRepository _users;

    public TimesheetService(ITimesheetRepository repo, IUserRepository users)
    {
        _repo = repo; _users = users;
    }

    public async Task<TimesheetResponse> CreateAsync(CreateTimesheetRequest req, CancellationToken ct)
    {
        if (!await _users.ExistsByIdAsync(req.UserId, ct)) {
            throw new KeyNotFoundException("User not found");
        }
        if (req.Rate < 0) throw new ArgumentOutOfRangeException(nameof(req.Rate));

        var ts = new TimesheetRecord
        {
            UserId = req.UserId,
            Description = req.Description,
            Rate = req.Rate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        ts = await _repo.AddAsync(ts, ct);
        return new TimesheetResponse(ts.Id, ts.UserId, ts.Description, ts.Rate, 0, 0m, null);
    }

    public async Task<TimesheetResponse?> GetAsync(Guid id, bool includeItems, CancellationToken ct)
    {
        var ts = await _repo.GetByIdAsync(id, includeItems, ct);
        if (ts is null) return null;

        var minutes = await _repo.SumMinutesAsync(ts.Id, ct);
        var cost = Math.Round((minutes / 60m) * ts.Rate, 2);

        List<LineItemResponse>? items = null;
        if (includeItems && ts.LineItems is not null)
        {
            items = ts.LineItems
                .OrderBy(li => li.WorkDate)
                .Select(li => new LineItemResponse(li.Id, li.WorkDate, li.Minutes, li.Notes))
                .ToList();
        }

        return new TimesheetResponse(ts.Id, ts.UserId, ts.Description, ts.Rate, minutes, cost, items);
    }

    public async Task<TimesheetResponse?> UpdateAsync(Guid id, UpdateTimesheetRequest req, CancellationToken ct)
    {
        var ts = await _repo.GetByIdAsync(id, includeItems: false, ct);
        if (ts is null) return null;

        ts.Description = req.Description;
        ts.Rate = req.Rate;
        ts.UpdatedAt = DateTime.UtcNow;
        await _repo.UpdateAsync(ts, ct);

        var minutes = await _repo.SumMinutesAsync(ts.Id, ct);
        var cost = Math.Round((minutes / 60m) * ts.Rate, 2);
        return new TimesheetResponse(ts.Id, ts.UserId, ts.Description, ts.Rate, minutes, cost, null);
    }

    public async Task<List<TimesheetCardResponse>> ListByUserAsync(Guid userId, CancellationToken ct)
    {
        var list = await _repo.ListByUserAsync(userId, ct);
        var result = new List<TimesheetCardResponse>(list.Count);
        foreach (var ts in list)
        {
            var minutes = await _repo.SumMinutesAsync(ts.Id, ct);
            var cost = Math.Round((minutes / 60m) * ts.Rate, 2);
            result.Add(new TimesheetCardResponse(ts.Id, ts.Description, ts.Rate, minutes, cost));
        }
        return result;
    }

    public async Task<LineItemResponse> AddItemAsync(Guid timesheetId, CreateLineItemRequest req, CancellationToken ct)
    {
        if (req.Minutes <= 0 || req.Minutes > 24 * 60)
            throw new ArgumentOutOfRangeException(nameof(req.Minutes));

        var item = new TimesheetLineItem
        {
            TimesheetId = timesheetId,
            WorkDate = req.WorkDate,
            Minutes = req.Minutes,
            Notes = req.Notes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        item = await _repo.AddItemAsync(item, ct);
        return new LineItemResponse(item.Id, item.WorkDate, item.Minutes, item.Notes);
    }

    public async Task<LineItemResponse?> UpdateItemAsync(Guid timesheetId, Guid itemId, UpdateLineItemRequest req, CancellationToken ct)
    {
        var item = await _repo.GetItemAsync(timesheetId, itemId, ct);
        if (item is null) return null;

        if (req.Minutes <= 0 || req.Minutes > 24 * 60)
            throw new ArgumentOutOfRangeException(nameof(req.Minutes));

        item.WorkDate = req.WorkDate;
        item.Minutes = req.Minutes;
        item.Notes = req.Notes;
        item.UpdatedAt = DateTime.UtcNow;

        await _repo.UpdateItemAsync(item, ct);
        return new LineItemResponse(item.Id, item.WorkDate, item.Minutes, item.Notes);
    }

    public async Task<bool> DeleteItemAsync(Guid timesheetId, Guid itemId, CancellationToken ct)
    {
        var item = await _repo.GetItemAsync(timesheetId, itemId, ct);
        if (item is null) return false;
        await _repo.DeleteItemAsync(item, ct);
        return true;
    }
}
