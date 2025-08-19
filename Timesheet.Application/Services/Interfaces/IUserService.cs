using Timesheet.Application.Transport;

namespace Timesheet.Application.Services.Interfaces;
public interface IUserService
{
    Task<UserResponse> CreateAsync(CreateUserRequest req, CancellationToken ct);
    Task<UserResponse?> GetAsync(Guid id, CancellationToken ct);
}
