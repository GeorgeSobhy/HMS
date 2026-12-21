using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HMS.Models.Requests.Auth;
using HMS.Services.Auth;

namespace HMS.API.Controllers
{
    [AllowAnonymous]
    public class AuthController : MyCustomControllerBase
    {
        private const string RefreshTokenCookieName = "refreshToken";
        private readonly IAuthService _authService;
        private readonly IWebHostEnvironment _environment;

        public AuthController(IAuthService authService, IWebHostEnvironment environment)
        {
            _authService = authService;
            _environment = environment;
        }

        // ─────────────────────────────────────────────
        // POST /api/v0.0/auth/register
        // ─────────────────────────────────────────────
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var result = await _authService.RegisterAsync(request);

            // Send refresh token as HttpOnly cookie
            SetRefreshTokenCookie(result.RefreshToken!, result.RefreshTokenExpiration);

            // Remove token from body (already in cookie)
            result.RefreshToken = null;

            return Ok(result);
        }

        // ─────────────────────────────────────────────
        // POST /api/v0.0/auth/login
        // ─────────────────────────────────────────────
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            var result = await _authService.LoginAsync(request);

            SetRefreshTokenCookie(result.RefreshToken!, result.RefreshTokenExpiration);
            result.RefreshToken = null;

            return Ok(result);
        }

        // ─────────────────────────────────────────────
        // POST /api/v0.0/auth/refresh-token
        // ─────────────────────────────────────────────
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            var token = Request.Cookies[RefreshTokenCookieName];

            if (string.IsNullOrEmpty(token))
                return BadRequest(new { message = "Refresh token cookie is missing." });

            var result = await _authService.RefreshTokenAsync(token);

            SetRefreshTokenCookie(result.RefreshToken!, result.RefreshTokenExpiration);
            result.RefreshToken = null;

            return Ok(result);
        }

        // ─────────────────────────────────────────────
        // POST /api/v0.0/auth/revoke-token
        // ─────────────────────────────────────────────
        [HttpPost("revoke-token")]
        public async Task<IActionResult> RevokeToken([FromBody] RevokeTokenRequest? body = null)
        {
            // Accept token from HttpOnly cookie first, then fall back to request body
            var token = Request.Cookies[RefreshTokenCookieName] ?? body?.Token;

            if (string.IsNullOrEmpty(token))
                return BadRequest(new { message = "Token is required." });

            var revoked = await _authService.RevokeTokenAsync(token);

            if (!revoked)
                return BadRequest(new { message = "Token is invalid or already inactive." });

            // Clear the cookie
            Response.Cookies.Delete(RefreshTokenCookieName);

            return Ok(new { message = "Token revoked successfully." });
        }

        // ─────────────────────────────────────────────
        // HELPER
        // ─────────────────────────────────────────────
        private void SetRefreshTokenCookie(string token, DateTime expires)
        {
            Response.Cookies.Append("refreshToken", token, new CookieOptions
            {
                HttpOnly = true,
                // The frontend and API are different origins in production.
                // SameSite=None is required for the browser to send this cookie
                // on a credentialed cross-origin refresh request.
                Secure = Request.IsHttps || !_environment.IsDevelopment(),
                SameSite = Request.IsHttps || !_environment.IsDevelopment()
                    ? SameSiteMode.None
                    : SameSiteMode.Lax,
                Expires = expires
            });
        }
    }
}
