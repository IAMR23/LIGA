using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using LigaFutbol.Application.Auth.DTOs;
using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace LigaFutbol.Infrastructure.Auth;

public sealed class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;
    private readonly IDateTimeService _dateTimeService;

    public TokenService(IConfiguration configuration, IDateTimeService dateTimeService)
    {
        _configuration = configuration;
        _dateTimeService = dateTimeService;
    }

    public string GenerateAccessToken(Usuario usuario, IEnumerable<string> roles)
    {
        var secret = _configuration["JWT_SECRET"] ?? throw new InvalidOperationException("JWT_SECRET no configurado");
        var issuer = _configuration["JWT_ISSUER"] ?? "LigaFutbol";
        var audience = _configuration["JWT_AUDIENCE"] ?? "LigaFutbolUsers";
        var expires = GetExpirations().AccessTokenExpiresAt;

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, usuario.Email),
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Username)
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(issuer, audience, claims, expires: expires, signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }

    public string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes);
    }

    public TokenExpirationDto GetExpirations()
    {
        var accessMinutes = int.TryParse(_configuration["JWT_EXPIRES_MINUTES"], out var minutes) ? minutes : 120;
        var refreshDays = int.TryParse(_configuration["REFRESH_TOKEN_EXPIRES_DAYS"], out var days) ? days : 7;
        return new TokenExpirationDto(
            _dateTimeService.UtcNow.AddMinutes(accessMinutes),
            _dateTimeService.UtcNow.AddDays(refreshDays));
    }
}

