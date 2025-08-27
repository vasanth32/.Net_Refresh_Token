using Microsoft.AspNetCore.Mvc;
using JwtRefreshToken.Models.DTOs;
using JwtRefreshToken.Services;

namespace JwtRefreshToken.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Register a new user
        /// </summary>
        /// <param name="request">Registration details</param>
        /// <returns>Authentication response with JWT and refresh token</returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var ipAddress = GetIpAddress();
            var response = await _userService.RegisterAsync(request, ipAddress);

            if (response == null)
                return BadRequest(new { message = "User with this email already exists" });

            SetTokenCookie(response.RefreshToken);
            
            return Ok(new 
            { 
                message = "Registration successful",
                user = new 
                {
                    response.Id,
                    response.Username,
                    response.Email
                },
                jwtToken = response.JwtToken
                // Refresh token is set in HTTP-only cookie for security
            });
        }

        /// <summary>
        /// Authenticate user and return JWT token
        /// </summary>
        /// <param name="request">Login credentials</param>
        /// <returns>Authentication response with JWT and refresh token</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var ipAddress = GetIpAddress();
            var response = await _userService.LoginAsync(request, ipAddress);

            if (response == null)
                return BadRequest(new { message = "Invalid email or password" });

            SetTokenCookie(response.RefreshToken);
            
            return Ok(new 
            { 
                message = "Login successful",
                user = new 
                {
                    response.Id,
                    response.Username,
                    response.Email
                },
                jwtToken = response.JwtToken
                // Refresh token is set in HTTP-only cookie for security
            });
        }

        /// <summary>
        /// Refresh JWT token using refresh token
        /// </summary>
        /// <param name="request">Refresh token request</param>
        /// <returns>New JWT token</returns>
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest? request)
        {
            // Try to get refresh token from request body or cookie
            var refreshToken = request?.RefreshToken ?? Request.Cookies["refreshToken"];

            if (string.IsNullOrEmpty(refreshToken))
                return BadRequest(new { message = "Refresh token is required" });

            // URL decode the refresh token (it might be encoded in either source)
            try
            {
                refreshToken = Uri.UnescapeDataString(refreshToken);
            }
            catch
            {
                // If decoding fails, use the original token (it wasn't URL encoded)
            }

            var ipAddress = GetIpAddress();
            var response = await _userService.RefreshTokenAsync(refreshToken, ipAddress);

            if (response == null)
                return BadRequest(new { message = "Invalid or expired refresh token" });

            SetTokenCookie(response.RefreshToken);
            
            return Ok(new 
            { 
                message = "Token refreshed successfully",
                user = new 
                {
                    response.Id,
                    response.Username,
                    response.Email
                },
                jwtToken = response.JwtToken
            });
        }

        /// <summary>
        /// Revoke refresh token
        /// </summary>
        /// <param name="request">Refresh token to revoke</param>
        /// <returns>Success message</returns>
        [HttpPost("revoke-token")]
        public async Task<IActionResult> RevokeToken([FromBody] RefreshTokenRequest? request)
        {
            // Try to get refresh token from request body or cookie
            var refreshToken = request?.RefreshToken ?? Request.Cookies["refreshToken"];

            if (string.IsNullOrEmpty(refreshToken))
                return BadRequest(new { message = "Refresh token is required" });

            // URL decode the refresh token (it might be encoded in either source)
            try
            {
                refreshToken = Uri.UnescapeDataString(refreshToken);
            }
            catch
            {
                // If decoding fails, use the original token (it wasn't URL encoded)
            }

            var ipAddress = GetIpAddress();
            var result = await _userService.RevokeTokenAsync(refreshToken, ipAddress);

            if (!result)
                return BadRequest(new { message = "Invalid refresh token" });

            // Clear the refresh token cookie
            Response.Cookies.Delete("refreshToken");
            
            return Ok(new { message = "Token revoked successfully" });
        }

        /// <summary>
        /// Logout user by revoking refresh token
        /// </summary>
        /// <returns>Success message</returns>
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var refreshToken = Request.Cookies["refreshToken"];

            if (!string.IsNullOrEmpty(refreshToken))
            {
                // URL decode the refresh token
                refreshToken = Uri.UnescapeDataString(refreshToken);
                var ipAddress = GetIpAddress();
                await _userService.RevokeTokenAsync(refreshToken, ipAddress);
            }

            // Clear the refresh token cookie
            Response.Cookies.Delete("refreshToken");
            
            return Ok(new { message = "Logout successful" });
        }

        #region Helper Methods

        private void SetTokenCookie(string token)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddDays(7), // Same as refresh token expiry
                Secure = false, // Set to true in production with HTTPS
                SameSite = SameSiteMode.Lax, // Changed from Strict to Lax for better compatibility
                IsEssential = true
            };
            Response.Cookies.Append("refreshToken", token, cookieOptions);
        }

        private string GetIpAddress()
        {
            if (Request.Headers.ContainsKey("X-Forwarded-For"))
                return Request.Headers["X-Forwarded-For"]!;
            else
                return HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "Unknown";
        }

        #endregion
    }
}
