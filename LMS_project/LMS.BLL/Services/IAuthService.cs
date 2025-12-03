using LMS.Models;

namespace LMS.BLL.Services;

public interface IAuthService
{
    Task<User?> AuthenticateAsync(string email, string password);
    Task<User> RegisterAsync(string name, string email, string password, UserRole role);
    string HashPassword(string password);
    bool VerifyPassword(string password, string hashedPassword);
}