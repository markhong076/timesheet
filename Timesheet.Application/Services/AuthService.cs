using BC = BCrypt.Net.BCrypt;
using Timesheet.Application.Services.Interfaces;
using Timesheet.Application.Transport;
using Timesheet.Infrastructure.Repositories.Interfaces;

namespace Timesheet.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly ITokenService _tokens;
    public AuthService(IUserRepository users, ITokenService tokens)
    { _users = users; _tokens = tokens; }

    public async Task<AuthResponse> SignInAsync(SignInRequest req, CancellationToken ct)
    {
        var user = await _users.GetByEmailAsync(req.Email.Trim(), ct) ?? throw new UnauthorizedAccessException("Invalid credentials");
        if (!BC.Verify(req.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials");
        var (jwt, expires) = _tokens.Create(user);
        return new AuthResponse(new UserResponse(user.Id, user.Email, user.FullName), jwt, expires);
    }
}