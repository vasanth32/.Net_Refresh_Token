using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using JwtRefreshToken.Data;
using JwtRefreshToken.Models;
using JwtRefreshToken.Models.DTOs;

namespace JwtRefreshToken.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IJwtService _jwtService;

        public UserService(AppDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        public async Task<AuthResponse?> RegisterAsync(RegisterRequest request, string ipAddress)
        {
            // Check if user already exists
            if (await _context.Users.AnyAsync(x => x.Email == request.Email))
                return null; // User already exists

            // Create new user
            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Generate tokens
            var jwtToken = _jwtService.GenerateJwtToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken(ipAddress);
            refreshToken.UserId = user.Id;

            // Save refresh token
            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            return new AuthResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                JwtToken = jwtToken,
                RefreshToken = refreshToken.Token
            };
        }

        public async Task<AuthResponse?> LoginAsync(LoginRequest request, string ipAddress)
        {
            var user = await _context.Users
                .Include(x => x.RefreshTokens)
                .SingleOrDefaultAsync(x => x.Email == request.Email);

            // Validate user and password
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return null;

            // Generate tokens
            var jwtToken = _jwtService.GenerateJwtToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken(ipAddress);
            refreshToken.UserId = user.Id;

            // Remove old refresh tokens (keep only the last 5)
            var oldTokens = user.RefreshTokens
                .Where(x => !x.IsActive)
                .OrderBy(x => x.Created)
                .Take(user.RefreshTokens.Count - 5);
            
            _context.RefreshTokens.RemoveRange(oldTokens);

            // Save new refresh token
            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            return new AuthResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                JwtToken = jwtToken,
                RefreshToken = refreshToken.Token
            };
        }

        public async Task<AuthResponse?> RefreshTokenAsync(string token, string ipAddress)
        {
            var refreshToken = await _context.RefreshTokens
                .Include(x => x.User)
                .SingleOrDefaultAsync(x => x.Token == token);

            // Validate refresh token
            if (refreshToken == null || !refreshToken.IsActive)
                return null;

            // Replace old refresh token with a new one
            var newRefreshToken = _jwtService.GenerateRefreshToken(ipAddress);
            newRefreshToken.UserId = refreshToken.UserId;
            _jwtService.RevokeToken(refreshToken, ipAddress, newRefreshToken.Token);

            _context.RefreshTokens.Add(newRefreshToken);
            await _context.SaveChangesAsync();

            // Generate new jwt token
            var jwtToken = _jwtService.GenerateJwtToken(refreshToken.User);

            return new AuthResponse
            {
                Id = refreshToken.User.Id,
                Username = refreshToken.User.Username,
                Email = refreshToken.User.Email,
                JwtToken = jwtToken,
                RefreshToken = newRefreshToken.Token
            };
        }

        public async Task<bool> RevokeTokenAsync(string token, string ipAddress)
        {
            var refreshToken = await _context.RefreshTokens
                .SingleOrDefaultAsync(x => x.Token == token);

            if (refreshToken == null || !refreshToken.IsActive)
                return false;

            _jwtService.RevokeToken(refreshToken, ipAddress);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.SingleOrDefaultAsync(x => x.Email == email);
        }
    }
}
