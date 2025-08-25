using JwtRefreshToken.Models;
using JwtRefreshToken.Models.DTOs;

namespace JwtRefreshToken.Services
{
    public interface IUserService
    {
        Task<AuthResponse?> RegisterAsync(RegisterRequest request, string ipAddress);
        Task<AuthResponse?> LoginAsync(LoginRequest request, string ipAddress);
        Task<AuthResponse?> RefreshTokenAsync(string token, string ipAddress);
        Task<bool> RevokeTokenAsync(string token, string ipAddress);
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
    }
}
