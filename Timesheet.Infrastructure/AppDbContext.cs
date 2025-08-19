using Microsoft.EntityFrameworkCore;

namespace Timesheet.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    // Example table so EF sees at least one entity
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(eb =>
        {
            eb.HasKey(x => x.Id);
            eb.Property(x => x.Email).IsRequired();
            eb.Property(x => x.FullName).IsRequired();
            eb.Property(x => x.Role).IsRequired();
        });
    }
}

// Minimal entity so the model builds
public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Role { get; set; } = "employee";
}
