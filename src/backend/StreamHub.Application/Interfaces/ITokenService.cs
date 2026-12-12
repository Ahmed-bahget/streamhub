using StreamHub.Domain.Entities;

namespace StreamHub.Application.Interfaces;

public interface ITokenService
{
    string CreateAccessToken(User user);
    string GenerateRefreshToken();
    string HashToken(string token);
}