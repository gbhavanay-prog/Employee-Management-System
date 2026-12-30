using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Services;

namespace EmployeeManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        private const string RefreshTokenCookieName =
            "refreshToken";

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // REGISTER USER

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterDto registerDto)
        {
            var result =
                await _authService.RegisterAsync(registerDto);

            if (!result)
            {
                return Conflict(new
                {
                    message = "Email already exists."
                });
            }

            return StatusCode(201, new
            {
                message = "Registration successful."
            });
        }

        // LOGIN USER

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginDto loginDto)
        {
            var result =
                await _authService.LoginAsync(loginDto);

            if (result == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            // SET REFRESH TOKEN COOKIE

            SetRefreshTokenCookie(
                result.RefreshToken,
                result.RefreshTokenExpiresAt
            );

            // RETURN ONLY PUBLIC AUTHENTICATION RESPONSE

            return Ok(result.Response);
        }

        // REFRESH TOKEN

        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            var refreshToken =
                Request.Cookies[RefreshTokenCookieName];

            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return Unauthorized(new
                {
                    message = "Refresh token is missing."
                });
            }

            var result =
                await _authService.RefreshTokenAsync(
                    refreshToken
                );

            if (result == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid or expired refresh token."
                });
            }

            // REPLACE OLD COOKIE WITH NEW REFRESH TOKEN

            SetRefreshTokenCookie(
                result.RefreshToken,
                result.RefreshTokenExpiresAt
            );

            return Ok(result.Response);
        }

        // LOGOUT USER

        [AllowAnonymous]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var refreshToken =
                Request.Cookies[RefreshTokenCookieName];

            if (!string.IsNullOrWhiteSpace(refreshToken))
            {
                await _authService.RevokeRefreshTokenAsync(
                    refreshToken
                );
            }

            // DELETE REFRESH TOKEN COOKIE

            Response.Cookies.Delete(
                RefreshTokenCookieName,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Path = "/api/Auth"
                }
            );

            return Ok(new
            {
                message = "Logout successful."
            });
        }

        // CREATE SECURE REFRESH TOKEN COOKIE

        private void SetRefreshTokenCookie(
            string refreshToken,
            DateTime expiresAt)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,

                Secure = true,

                SameSite = SameSiteMode.Strict,

                Expires = new DateTimeOffset(expiresAt),

                Path = "/api/Auth"
            };

            Response.Cookies.Append(
                RefreshTokenCookieName,
                refreshToken,
                cookieOptions
            );
        }
    }
}