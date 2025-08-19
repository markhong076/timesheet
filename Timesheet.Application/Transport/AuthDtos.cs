namespace Timesheet.Application.Transport;

public record SignInRequest(string Email, string Password);
public record AuthResponse(UserResponse User, string AccessToken, DateTime ExpiresAt);