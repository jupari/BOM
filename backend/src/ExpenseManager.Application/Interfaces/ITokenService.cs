using System.Security.Claims;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateAccessToken(User user, int expirationMinutes);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
