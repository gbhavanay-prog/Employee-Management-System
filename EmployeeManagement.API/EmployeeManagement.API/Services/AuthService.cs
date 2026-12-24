
using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;

        private readonly IJwtService _jwtService;

        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthService(
            AppDbContext context,
            IJwtService jwtService,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _jwtService = jwtService;
            _passwordHasher = passwordHasher;
        }


        // REGISTER USER

        public async Task<bool> RegisterAsync(
            RegisterDto registerDto)
        {
            var email = registerDto.Email
                .Trim()
                .ToLowerInvariant();


            // CHECK DUPLICATE EMAIL

            var existingUser = await _context.Users
                .AnyAsync(u => u.Email == email);

            if (existingUser)
            {
                return false;
            }


            // CREATE USER

            var user = new User
            {
                Username = registerDto.Username.Trim(),

                Email = email,

                Role = UserRoles.User,

                CreatedAt = DateTime.UtcNow
            };


            // HASH PASSWORD

            user.PasswordHash =
                _passwordHasher.HashPassword(
                    user,
                    registerDto.Password
                );


            // SAVE USER

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return true;
        }


        // LOGIN USER

        public async Task<AuthResponseDto?> LoginAsync(
            LoginDto loginDto)
        {
            var email = loginDto.Email
                .Trim()
                .ToLowerInvariant();


            // FIND USER

            var user = await _context.Users
                .FirstOrDefaultAsync(
                    u => u.Email == email
                );

            if (user == null)
            {
                return null;
            }


            // VERIFY PASSWORD

            var result =
                _passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    loginDto.Password
                );

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }


            // UPDATE PASSWORD HASH IF REQUIRED

            if (result ==
                PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash =
                    _passwordHasher.HashPassword(
                        user,
                        loginDto.Password
                    );

                await _context.SaveChangesAsync();
            }


            // GENERATE JWT TOKEN

            var token = _jwtService.GenerateToken(
                user.UserId.ToString(),
                user.Username,
                user.Role
            );


            // RETURN AUTHENTICATION RESPONSE

            return new AuthResponseDto
            {
                UserId = user.UserId,

                Username = user.Username,

                Email = user.Email,

                Role = user.Role,

                Token = token
            };
        }
    }
}
