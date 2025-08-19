// Timesheet.Infrastructure/AppDbContext.cs
using Microsoft.EntityFrameworkCore;

namespace Timesheet.Infrastructure;

// Assuming your entities live in Timesheet.Core.Models (adjust if needed)
using Timesheet.Core.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<TimesheetRecord> Timesheets => Set<TimesheetRecord>();
    public DbSet<TimesheetLineItem> TimesheetLineItems => Set<TimesheetLineItem>();

    // (Optional) if you created a read-only model for the totals view
    // public DbSet<TimesheetTotals> TimesheetTotals => Set<TimesheetTotals>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // USERS
        modelBuilder.Entity<User>(eb =>
        {
            eb.ToTable("users");
            eb.HasKey(x => x.Id);
            eb.Property(x => x.Id).ValueGeneratedOnAdd();
            eb.Property(x => x.Email).IsRequired();
            eb.Property(x => x.PasswordHash).IsRequired();
            eb.Property(x => x.FullName).IsRequired();

            eb.Property(x => x.CreatedAt)
              .HasColumnType("timestamptz")
              .HasDefaultValueSql("now()");
            eb.Property(x => x.UpdatedAt)
              .HasColumnType("timestamptz")
              .HasDefaultValueSql("now()");

            eb.HasIndex(x => x.Email).IsUnique();
        });

        // TIMESHEETS
        modelBuilder.Entity<TimesheetRecord>(eb =>
        {
            eb.ToTable("timesheets");
            eb.HasKey(x => x.Id);
            eb.Property(x => x.Id).ValueGeneratedOnAdd();

            eb.Property(x => x.Description);
            eb.Property(x => x.Rate)
              .HasPrecision(12, 2)   // maps to numeric(12,2)
              .IsRequired();

            eb.Property(x => x.CreatedAt)
              .HasColumnType("timestamptz")
              .HasDefaultValueSql("now()");
            eb.Property(x => x.UpdatedAt)
              .HasColumnType("timestamptz")
              .HasDefaultValueSql("now()");

            // FK: Timesheet belongs to a User
            eb.HasOne(x => x.User)
              .WithMany(u => u.Timesheets)
              .HasForeignKey(x => x.UserId)
              .OnDelete(DeleteBehavior.Cascade);

            eb.HasIndex(x => x.UserId);
        });

        // LINE ITEMS
        modelBuilder.Entity<TimesheetLineItem>(eb =>
        {
            eb.ToTable("timesheet_line_items");
            eb.HasKey(x => x.Id);
            eb.Property(x => x.Id).ValueGeneratedOnAdd();

            // Use DateOnly if your entity uses DateOnly; keep column as date
            eb.Property(x => x.WorkDate)
              .HasColumnType("date")
              .IsRequired();

            eb.Property(x => x.Minutes)
              .IsRequired();

            eb.Property(x => x.Notes);

            eb.Property(x => x.CreatedAt)
              .HasColumnType("timestamptz")
              .HasDefaultValueSql("now()");
            eb.Property(x => x.UpdatedAt)
              .HasColumnType("timestamptz")
              .HasDefaultValueSql("now()");

            // FK: LineItem belongs to a Timesheet
            eb.HasOne(x => x.Timesheet)
              .WithMany(t => t.LineItems)
              .HasForeignKey(x => x.TimesheetId)
              .OnDelete(DeleteBehavior.Cascade);

            eb.HasIndex(x => x.TimesheetId);
            eb.HasIndex(x => x.WorkDate);
        });

        base.OnModelCreating(modelBuilder);
    }
}
