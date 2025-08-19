namespace Timesheet.Core.Models;

public class TimesheetLineItem
{
    public Guid Id {get; set;}

    public Guid TimesheetId {get; set;}

    public TimesheetRecord? Timesheet {get; set;}

    public DateOnly WorkDate {get; set;}
    
    public int Minutes {get; set;}
    
    public string? Notes {get; set;}

    public DateTime CreatedAt {get; set;}

    public DateTime UpdatedAt {get; set;}
}