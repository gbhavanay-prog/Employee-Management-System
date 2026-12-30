using EmployeeManagement.API.DTOs;

namespace EmployeeManagement.API.Services
{
    public class AuthResult
    {
        public AuthResponseDto Response { get; set; } = new();

        public string RefreshToken { get; set; } = string.Empty;

        public DateTime RefreshTokenExpiresAt { get; set; }
    }
}