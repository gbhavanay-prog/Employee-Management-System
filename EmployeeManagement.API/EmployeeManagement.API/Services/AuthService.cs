using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;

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

        public async Task<AuthResult?> LoginAsync(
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

            // GENERATE AND STORE TOKENS

            var authResult = CreateAuthResult(user);

            await _context.SaveChangesAsync();

            return authResult;
        }

        // REFRESH TOKEN ROTATION

        public async Task<AuthResult?> RefreshTokenAsync(
            string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return null;
            }

            // HASH INCOMING REFRESH TOKEN

            var tokenHash =
                _jwtService.HashRefreshToken(refreshToken);

            // START DATABASE TRANSACTION

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var now = DateTime.UtcNow;

            // FIND EXISTING REFRESH TOKEN

            var existingToken = await _context.RefreshTokens
                .AsNoTracking()
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(
                    rt => rt.TokenHash == tokenHash
                );

            // VALIDATE REFRESH TOKEN

            if (existingToken == null ||
                existingToken.RevokedAt != null ||
                existingToken.ExpiresAt <= now)
            {
                return null;
            }

            // ATOMICALLY REVOKE OLD REFRESH TOKEN

            var revokedRows = await _context.RefreshTokens
                .Where(rt =>
                    rt.RefreshTokenId ==
                        existingToken.RefreshTokenId &&
                    rt.RevokedAt == null &&
                    rt.ExpiresAt > DateTime.UtcNow)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        rt => rt.RevokedAt,
                        (DateTime?)now
                    )
                );

            if (revokedRows != 1)
            {
                return null;
            }

            // GENERATE NEW ACCESS AND REFRESH TOKENS

            var authResult =
                CreateAuthResult(existingToken.User);

            await _context.SaveChangesAsync();

            // COMMIT TOKEN ROTATION

            await transaction.CommitAsync();

            return authResult;
        }

        // REVOKE REFRESH TOKEN DURING LOGOUT

        public async Task RevokeRefreshTokenAsync(
            string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return;
            }

            var tokenHash =
                _jwtService.HashRefreshToken(refreshToken);

            var now = DateTime.UtcNow;

            await _context.RefreshTokens
                .Where(rt =>
                    rt.TokenHash == tokenHash &&
                    rt.RevokedAt == null)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        rt => rt.RevokedAt,
                        (DateTime?)now
                    )
                );
        }

        // GENERATE ACCESS AND REFRESH TOKENS

        private AuthResult CreateAuthResult(User user)
        {
            // GENERATE JWT ACCESS TOKEN

            var token = _jwtService.GenerateToken(
                user.UserId.ToString(),
                user.Username,
                user.Role
            );

            // GENERATE SECURE REFRESH TOKEN

            var refreshToken =
                _jwtService.GenerateRefreshToken();

            var now = DateTime.UtcNow;

            var refreshTokenExpiresAt = now.AddDays(7);

            // CREATE REFRESH TOKEN DATABASE RECORD

            var refreshTokenEntity = new RefreshToken
            {
                TokenHash =
                    _jwtService.HashRefreshToken(refreshToken),

                UserId = user.UserId,

                CreatedAt = now,

                ExpiresAt = refreshTokenExpiresAt
            };

            // ADD REFRESH TOKEN TO DATABASE CONTEXT

            _context.RefreshTokens.Add(refreshTokenEntity);

            // READ ACCESS TOKEN EXPIRATION

            var jwtToken = new JwtSecurityTokenHandler()
                .ReadJwtToken(token);

            // RETURN AUTHENTICATION RESULT

            return new AuthResult
            {
                Response = new AuthResponseDto
                {
                    UserId = user.UserId,

                    Username = user.Username,

                    Email = user.Email,

                    Role = user.Role,

                    Token = token,

                    ExpiresAt = jwtToken.ValidTo
                },

                RefreshToken = refreshToken,

                RefreshTokenExpiresAt = refreshTokenExpiresAt
            };
        }
    }
}