using Timesheet.Application.Transport;

namespace Timesheet.Application.Services.Interfaces;
public interface ITimesheetService
{
    Task<TimesheetResponse> CreateAsync(CreateTimesheetRequest req, CancellationToken ct);
    Task<TimesheetResponse?> GetAsync(Guid id, bool includeItems, CancellationToken ct);
    Task<TimesheetResponse?> UpdateAsync(Guid id, UpdateTimesheetRequest req, CancellationToken ct);
    Task<List<TimesheetCardResponse>> ListByUserAsync(Guid userId, CancellationToken ct);

    Task<LineItemResponse> AddItemAsync(Guid timesheetId, CreateLineItemRequest req, CancellationToken ct);
    Task<LineItemResponse?> UpdateItemAsync(Guid timesheetId, Guid itemId, UpdateLineItemRequest req, CancellationToken ct);
    Task<bool> DeleteItemAsync(Guid timesheetId, Guid itemId, CancellationToken ct);
}
