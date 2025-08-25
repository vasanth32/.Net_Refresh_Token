using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using JwtRefreshToken.Services;

namespace JwtRefreshToken.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Get current user profile (requires valid JWT token)
        /// </summary>
        /// <returns>User profile information</returns>
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = GetCurrentUserId();
            var user = await _userService.GetByIdAsync(userId);

            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(new
            {
                id = user.Id,
                username = user.Username,
                email = user.Email,
                createdAt = user.CreatedAt
            });
        }

        /// <summary>
        /// Get all users (requires valid JWT token) - Demo endpoint
        /// </summary>
        /// <returns>List of all users</returns>
        [HttpGet("all")]
        public IActionResult GetAllUsers()
        {
            var currentUser = GetCurrentUserName();
            
            return Ok(new
            {
                message = $"Hello {currentUser}! This is a protected endpoint.",
                timestamp = DateTime.UtcNow,
                tip = "You successfully accessed this endpoint with a valid JWT token!"
            });
        }

        /// <summary>
        /// Admin only endpoint (demonstrates role-based authorization)
        /// </summary>
        /// <returns>Admin data</returns>
        [HttpGet("admin")]
        [Authorize(Roles = "Admin")] // This would require role claims in JWT
        public IActionResult GetAdminData()
        {
            return Ok(new
            {
                message = "This is admin-only data",
                secretData = "Top secret information",
                timestamp = DateTime.UtcNow
            });
        }

        #region Helper Methods

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        private string GetCurrentUserName()
        {
            return User.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown";
        }

        private string GetCurrentUserEmail()
        {
            return User.FindFirst(ClaimTypes.Email)?.Value ?? "Unknown";
        }

        #endregion
    }
}
