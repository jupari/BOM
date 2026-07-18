using MediatR;
using ExpenseManager.Application.Features.Auth.Commands;
using ExpenseManager.Application.DTOs.Auth;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Application.Services;

namespace ExpenseManager.Application.Features.Auth.Handlers;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    private readonly ISecurityPolicyService _securityPolicyService;

    public RefreshTokenCommandHandler(
        IUnitOfWork unitOfWork,
        ITokenService tokenService,
        ISecurityPolicyService securityPolicyService)
    {
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
        _securityPolicyService = securityPolicyService;
    }

    public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var refreshToken = await _unitOfWork.RefreshTokens.GetByTokenAsync(request.RefreshToken, cancellationToken);

        if (refreshToken == null || !refreshToken.IsActive)
        {
            throw new InvalidOperationException("Invalid or expired refresh token");
        }

        var user = refreshToken.User ?? throw new InvalidOperationException("User not found");

        if (!user.IsActive)
        {
            throw new InvalidOperationException("User is inactive");
        }

        refreshToken.RevokedAt = DateTime.UtcNow;

        var policy = await _securityPolicyService.GetOrCreateAsync(user.CompanyId, cancellationToken);

        return await AuthTokenIssuer.IssueAsync(_unitOfWork, _tokenService, user, policy, cancellationToken);
    }
}
