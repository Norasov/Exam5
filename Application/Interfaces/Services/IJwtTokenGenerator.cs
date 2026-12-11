using System.Security.Claims;

namespace Application.Interfaces.Services;

public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpiresAt) GenerateToken(
        string userId,
        string userName,
        string? email,
        IList<string> roles,
        IList<Claim> claims);
}
