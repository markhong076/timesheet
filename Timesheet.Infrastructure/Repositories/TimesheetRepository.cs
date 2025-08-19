using Microsoft.EntityFrameworkCore;
using Timesheet.Core.Models;
using Timesheet.Infrastructure.Repositories.Interfaces;

namespace Timesheet.Infrastructure.Repositories;
public class TimesheetRepository : ITimesheetRepository
{
    private readonly AppDbContext _db;
    public TimesheetRepository(AppDbContext db) => _db = db;

    public async Task<TimesheetRecord> AddAsync(TimesheetRecord ts, CancellationToken ct)
    {
        _db.Timesheets.Add(ts);
        await _db.SaveChangesAsync(ct);
        return ts;
    }

    public Task<TimesheetRecord?> GetByIdAsync(Guid id, bool includeItems, CancellationToken ct)
    {
        var q = _db.Timesheets.AsNoTracking().Where(t => t.Id == id);
        if (includeItems) q = q.Include(t => t.LineItems.OrderBy(li => li.WorkDate));
        return q.FirstOrDefaultAsync(ct);
    }

    public async Task UpdateAsync(TimesheetRecord ts, CancellationToken ct)
    {
        _db.Timesheets.Update(ts);
        await _db.SaveChangesAsync(ct);
    }

    public Task<List<TimesheetRecord>> ListByUserAsync(Guid userId, CancellationToken ct) =>
        _db.Timesheets.AsNoTracking()
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(ct);

    public Task<int> SumMinutesAsync(Guid timesheetId, CancellationToken ct) =>
        _db.TimesheetLineItems
           .Where(li => li.TimesheetId == timesheetId)
           .SumAsync(li => (int?)li.Minutes, ct)
        .ContinueWith(t => t.Result ?? 0, ct);

    public async Task<TimesheetLineItem> AddItemAsync(TimesheetLineItem item, CancellationToken ct)
    {
        _db.TimesheetLineItems.Add(item);
        await _db.SaveChangesAsync(ct);
        return item;
    }

    public Task<TimesheetLineItem?> GetItemAsync(Guid timesheetId, Guid itemId, CancellationToken ct) =>
        _db.TimesheetLineItems.FirstOrDefaultAsync(li => li.Id == itemId && li.TimesheetId == timesheetId, ct);

    public async Task UpdateItemAsync(TimesheetLineItem item, CancellationToken ct)
    {
        _db.TimesheetLineItems.Update(item);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteItemAsync(TimesheetLineItem item, CancellationToken ct)
    {
        _db.TimesheetLineItems.Remove(item);
        await _db.SaveChangesAsync(ct);
    }
}
