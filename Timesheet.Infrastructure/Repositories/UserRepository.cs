using Microsoft.EntityFrameworkCore;
using Timesheet.Core.Models;
using Timesheet.Infrastructure.Repositories.Interfaces;

namespace Timesheet.Infrastructure.Repositories;
public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    public UserRepository(AppDbContext db) => _db = db;

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct) =>
        _db.Users.AnyAsync(u => u.Email == email, ct);

    public async Task<User> AddAsync(User user, CancellationToken ct)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);
        return user;
    }

    public Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct) =>
        _db.Users.AnyAsync(u => u.Id == id, ct);

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);
    
    public Task<User?> GetByEmailAsync(string email, CancellationToken ct) => 
        _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
}
