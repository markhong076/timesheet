using Timesheet.Core.Models;

namespace Timesheet.Infrastructure.Repositories.Interfaces;
public interface ITimesheetRepository
{
    Task<Timesheet> AddAsync(Timesheet ts, CancellationToken ct);
    Task<Timesheet?> GetByIdAsync(Guid id, bool includeItems, CancellationToken ct);
    Task UpdateAsync(Timesheet ts, CancellationToken ct);
    Task<List<Timesheet>> ListByUserAsync(Guid userId, CancellationToken ct);

    Task<int> SumMinutesAsync(Guid timesheetId, CancellationToken ct);
    Task<TimesheetLineItem> AddItemAsync(TimesheetLineItem item, CancellationToken ct);
    Task<TimesheetLineItem?> GetItemAsync(Guid timesheetId, Guid itemId, CancellationToken ct);
    Task UpdateItemAsync(TimesheetLineItem item, CancellationToken ct);
    Task DeleteItemAsync(TimesheetLineItem item, CancellationToken ct);
}
