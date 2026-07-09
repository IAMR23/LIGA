using LigaFutbol.Application.Auth.DTOs;
using LigaFutbol.Domain.Entities;

namespace LigaFutbol.Application.Common.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(Usuario usuario, IEnumerable<string> roles);
    string GenerateRefreshToken();
    string HashToken(string token);
    TokenExpirationDto GetExpirations();
}

