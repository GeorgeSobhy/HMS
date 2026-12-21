using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using HMS.Entities.Identity;
using HMS.Models.Requests.Auth;
using HMS.Models.Responses;
using HMS.Services.Exceptions;
using HMS.Services.Jwt;
using HMS.Settings.Enums;

namespace HMS.Services.Auth
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginDto request);
        Task<AuthResponse> RefreshTokenAsync(string token);
        Task<bool> RevokeTokenAsync(string token);
    }

    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly JwtService _jwtService;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            JwtService jwtService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {


            if (await _userManager.Users.AnyAsync(u => u.PhoneNumber == request.PhoneNumber))
                throw new UserAlreadyExistsExceptionPhoneNumber(request.PhoneNumber);

            if (await _userManager.Users.AnyAsync(u => u.UserName == request.UserName))
                throw new UserAlreadyExistsExceptionUserName(request.UserName);

            var user = new ApplicationUser
            {
                UserName = request.UserName,      
                PhoneNumber = request.PhoneNumber,
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new GenericException(errors, StatusCodes.Status400BadRequest);
            }

            await _userManager.AddToRoleAsync(user, DefaultRoles.Customer.ToString());

            // Load user with RefreshTokens included
            var loadedUser = await _userManager.Users
                .Include(u => u.RefreshTokens)
                .SingleAsync(u => u.Id == user.Id);

            return await BuildAuthResponseAsync(loadedUser);
        }

        public async Task<AuthResponse> LoginAsync(LoginDto request)
        {
            var user = await _userManager.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber);

            if (user is null)
                throw new InvalidCredentialsException();

            var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
            if (!signInResult.Succeeded)
                throw new InvalidCredentialsException();

            return await BuildAuthResponseAsync(user);
        }

        public async Task<AuthResponse> RefreshTokenAsync(string token)
        {
            var user = await _userManager.Users
                .Include(u => u.RefreshTokens)
                .SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == token));

            if (user is null)
                throw new GenericException("Token did not match any user.", StatusCodes.Status401Unauthorized);

            var existingToken = user.RefreshTokens.Single(t => t.Token == token);

            if (!existingToken.IsActive)
                throw new GenericException("Token is not active.", StatusCodes.Status401Unauthorized);

            // Rotate: revoke the current token and issue a fresh one
            existingToken.RevokedOn = DateTime.UtcNow;

            var newRefreshToken = _jwtService.CreateRefreshToken();
            user.RefreshTokens.Add(newRefreshToken);

            // Keep the list tidy — remove expired/revoked tokens
            user.RefreshTokens.RemoveAll(t => !t.IsActive && t.Token != newRefreshToken.Token);

            await _userManager.UpdateAsync(user);

            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwtService.GenerateToken(user.Id, user.UserName!, user.PhoneNumber!, roles);

            return new AuthResponse
            {
                Success = true,
                Token = accessToken.Token,
                ExpiresOn = accessToken.ExpiresOn,
                Username = user.UserName,
                Roles = roles.ToList(),
                RefreshToken = newRefreshToken.Token,
                RefreshTokenExpiration = newRefreshToken.ExpiresOn
            };
        }

        public async Task<bool> RevokeTokenAsync(string token)
        {
            var user = await _userManager.Users
                .Include(u => u.RefreshTokens)
                .SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == token));

            if (user is null)
                return false;

            var refreshToken = user.RefreshTokens.SingleOrDefault(t => t.Token == token);

            if (refreshToken is null || !refreshToken.IsActive)
                return false;

            refreshToken.RevokedOn = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        private async Task<AuthResponse> BuildAuthResponseAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwtService.GenerateToken(user.Id, user.UserName!, user.PhoneNumber!, roles);

            // Reuse an already active refresh token or create a new one
            var activeRefreshToken = user.RefreshTokens.FirstOrDefault(t => t.IsActive);
            if (activeRefreshToken is null)
            {
                activeRefreshToken = _jwtService.CreateRefreshToken();
                user.RefreshTokens.Add(activeRefreshToken);
                await _userManager.UpdateAsync(user);
            }

            return new AuthResponse
            {
                Success = true,
                Token = accessToken.Token,
                ExpiresOn = accessToken.ExpiresOn,
                Username = user.UserName,
                Roles = roles.ToList(),
                RefreshToken = activeRefreshToken.Token,
                RefreshTokenExpiration = activeRefreshToken.ExpiresOn
            };
        }
    }
}
