using System.ComponentModel.DataAnnotations;

namespace JwtRefreshToken.Models.DTOs
{
    public class RefreshTokenRequest
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
