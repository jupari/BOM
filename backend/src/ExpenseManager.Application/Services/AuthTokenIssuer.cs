using ExpenseManager.Application.Common;
using ExpenseManager.Application.DTOs.Auth;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Services;

public static class AuthTokenIssuer
{
    public static async Task<AuthResponse> IssueAsync(
        IUnitOfWork unitOfWork,
        ITokenService tokenService,
        User user,
        SecurityPolicy policy,
        CancellationToken cancellationToken)
    {
        var mustChangePassword = user.MustChangePassword || IsPasswordExpired(user, policy);

        var accessToken = tokenService.GenerateAccessToken(user, policy.AccessTokenMinutes);
        var refreshToken = tokenService.GenerateRefreshToken();

        var refreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(policy.RefreshTokenDays)
        };

        unitOfWork.RefreshTokens.Add(refreshTokenEntity);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponse
        {
            UserId = user.Id,
            Email = user.Email,
            Name = user.Name,
            Role = user.Role.ToString(),
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(policy.AccessTokenMinutes),
            EnabledModules = AppModuleConverter.ToList(user.EnabledModules),
            MustChangePassword = mustChangePassword
        };
    }

    public static bool IsPasswordExpired(User user, SecurityPolicy policy)
    {
        if (policy.PasswordExpirationDays <= 0 || user.PasswordChangedAt == null)
        {
            return false;
        }

        return (DateTime.UtcNow - user.PasswordChangedAt.Value).TotalDays > policy.PasswordExpirationDays;
    }

    public static async Task RevokeActiveTokensAsync(IUnitOfWork unitOfWork, Guid userId, CancellationToken cancellationToken)
    {
        var activeTokens = await unitOfWork.RefreshTokens.GetActiveByUserIdAsync(userId, cancellationToken);
        foreach (var token in activeTokens)
        {
            token.RevokedAt = DateTime.UtcNow;
        }
    }
}
