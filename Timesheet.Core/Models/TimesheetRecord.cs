namespace Timesheet.Core.Models;

public class TimesheetRecord
{
    public Guid Id {get; set;}

    public Guid UserId {get; set;}

    public User? User {get; set;}

    public string? Description {get; set;}

    public decimal Rate {get; set;}

    public DateTime CreatedAt {get; set;}

    public DateTime UpdatedAt {get; set;}

    public ICollection<TimesheetLineItem> LineItems {get; set;} = new List<TimesheetLineItem>();
}