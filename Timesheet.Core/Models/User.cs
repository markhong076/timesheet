namespace Timesheet.Core.Models;

public class User
{
    public Guid Id {get; set;}

    public string Email {get; set;}

    public string PasswordHash {get; set;}

    public string FullName {get; set;}

    public DateTime CreatedAt {get; set;}

    public DateTime UpdatedAt {get; set;}

    public ICollection<TimesheetRecord> Timesheets {get; set;} = new List<TimesheetRecord>();
}