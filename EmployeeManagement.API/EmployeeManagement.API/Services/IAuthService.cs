using EmployeeManagement.API.DTOs;

namespace EmployeeManagement.API.Services
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(
            RegisterDto registerDto
        );

        Task<AuthResult?> LoginAsync(
            LoginDto loginDto
        );

        Task<AuthResult?> RefreshTokenAsync(
            string refreshToken
        );

        Task RevokeRefreshTokenAsync(
            string refreshToken
        );
    }
}