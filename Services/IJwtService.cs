using JwtRefreshToken.Models;
using JwtRefreshToken.Models.DTOs;

namespace JwtRefreshToken.Services
{
    public interface IJwtService
    {
        string GenerateJwtToken(User user);
        RefreshToken GenerateRefreshToken(string ipAddress);
        string? ValidateJwtToken(string token);
        RefreshToken? GetRefreshToken(string token);
        void RevokeToken(RefreshToken token, string ipAddress, string? replacedByToken = null);
    }
}
