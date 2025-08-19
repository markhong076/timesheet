using Timesheet.Core.Models;
namespace Timesheet.Application.Services.Interfaces;

public interface ITokenService
{
    (string token, DateTime expiresAt) Create(User user);
}