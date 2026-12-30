
namespace EmployeeManagement.API.Services
{
    public interface IJwtService
    {
        string GenerateToken(
            string userId,
            string username,
            string role

        );
        string GenerateRefreshToken();

        string HashRefreshToken(string token);
    }

}
