// Timesheet.Application/Transport/Dtos.cs
namespace Timesheet.Application.Transport;

// Users
public record CreateUserRequest(string Email, string Password, string FullName);
public record UserResponse(Guid Id, string Email, string FullName);

// Timesheets
public record CreateTimesheetRequest(Guid UserId, string? Description, decimal Rate);
public record UpdateTimesheetRequest(string? Description, decimal Rate);

public record TimesheetResponse(
    Guid Id,
    Guid UserId,
    string? Description,
    decimal Rate,
    int TotalTimeMinutes,
    decimal TotalCost,
    List<LineItemResponse>? Items
);

public record TimesheetCardResponse(
    Guid Id,
    string? Description,
    decimal Rate,
    int TotalTimeMinutes,
    decimal TotalCost
);

// Line Items
public record CreateLineItemRequest(DateOnly WorkDate, int Minutes, string? Notes);
public record UpdateLineItemRequest(DateOnly WorkDate, int Minutes, string? Notes);
public record LineItemResponse(Guid Id, DateOnly WorkDate, int Minutes, string? Notes);
