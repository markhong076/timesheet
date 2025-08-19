using BCrypt.Net;
using Timesheet.Application.Services.Interfaces;
using Timesheet.Application.Transport;
using Timesheet.Core.Models;
using Timesheet.Infrastructure.Repositories.Interfaces;

namespace Timesheet.Application.Services;
public class UserService : IUserService
{
    private readonly IUserRepository _users;
    public UserService(IUserRepository users) => _users = users;

    public async Task<UserResponse> CreateAsync(CreateUserRequest req, CancellationToken ct)
    {
        if (await _users.EmailExistsAsync(req.Email, ct))
            throw new InvalidOperationException("Email already in use.");

        var user = new User
        {
            Email = req.Email.Trim(),
            FullName = req.FullName.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        user = await _users.AddAsync(user, ct);
        return new UserResponse(user.Id, user.Email, user.FullName);
    }

    public async Task<UserResponse?> GetAsync(Guid id, CancellationToken ct)
    {
        var user = await _users.GetByIdAsync(id, ct);
        return user is null ? null : new UserResponse(user.Id, user.Email, user.FullName);
    }
}
