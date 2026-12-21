using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using HMS.Entities.Identity;

namespace HMS.Services.Jwt
{
    public class JwtService
    {
        private readonly JwtSettings _jwt;

        // Refresh tokens live for 7 days by default
        private const int RefreshTokenExpireDays = 7;

        public JwtService(IOptions<JwtSettings> jwtOptions)
        {
            _jwt = jwtOptions.Value;
        }

        /// <summary>Generates a signed JWT access token.</summary>
        public (string Token, DateTime ExpiresOn) GenerateToken(string userId, string username, string phoneNumber, IEnumerable<string> roles)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var expiresOn = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);

            var claims = new List<Claim>
            {
                new Claim("sub", userId),
                new Claim("username", username),
                new Claim("phone", phoneNumber)
            };

            claims.AddRange(roles.Select(r => new Claim("role", r)));

            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: expiresOn,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return (new JwtSecurityTokenHandler().WriteToken(token), expiresOn);
        }

        /// <summary>Creates a cryptographically random opaque refresh token.</summary>
        public RefreshToken CreateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);

            return new RefreshToken
            {
                Token = Convert.ToBase64String(randomBytes),
                CreatedOn = DateTime.UtcNow,
                ExpiresOn = DateTime.UtcNow.AddDays(RefreshTokenExpireDays)
            };
        }
    }
}
