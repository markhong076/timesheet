using Timesheet.Application.Transport;
namespace Timesheet.Application.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> SignInAsync(SignInRequest req, CancellationToken ct);
}