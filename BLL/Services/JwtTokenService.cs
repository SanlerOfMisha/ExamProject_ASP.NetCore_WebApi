using BLL.DTO;
using Domain.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BLL.Services
{
    public class JwtTokenService(IConfiguration configuration)
    {
        public LoginResponseDto CreateToken(User user, List<string> roles)
        {
            var expires = DateTime.UtcNow.AddMinutes(int.Parse(configuration["JWT:expiresMinutes"] ?? "0"));
            var claims = new List<Claim>
            {
                new("MyClaim","DATA"),
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.UniqueName, user.UserName ?? "Deleted User"),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:key"] ?? "123--NOPRIVATEKEY--123"));
            var credential = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["JWT:issuer"],
                audience: configuration["JWT:audience"],
                claims:claims,
                expires:expires,
                signingCredentials:credential);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return new LoginResponseDto() { AccessToken = tokenString, ExpiresAtUtc = expires };
        }
    
        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToHexString(randomNumber);
            }
        }

        public string HashRefreshToken(string refreshToken)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(refreshToken);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToHexString(hash);
            }
        }


    }
}
