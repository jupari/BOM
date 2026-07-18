using MediatR;
using ExpenseManager.Application.Features.Admin.Queries;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class GetSecurityPolicyQueryHandler : IRequestHandler<GetSecurityPolicyQuery, SecurityPolicyResponse>
{
    private readonly ISecurityPolicyService _securityPolicyService;

    public GetSecurityPolicyQueryHandler(ISecurityPolicyService securityPolicyService)
    {
        _securityPolicyService = securityPolicyService;
    }

    public async Task<SecurityPolicyResponse> Handle(GetSecurityPolicyQuery request, CancellationToken cancellationToken)
    {
        var policy = await _securityPolicyService.GetOrCreateAsync(request.CompanyId, cancellationToken);

        return new SecurityPolicyResponse
        {
            Id = policy.Id,
            CompanyId = policy.CompanyId,
            PasswordMinLength = policy.PasswordMinLength,
            RequireUppercase = policy.RequireUppercase,
            RequireLowercase = policy.RequireLowercase,
            RequireDigit = policy.RequireDigit,
            RequireSpecialChar = policy.RequireSpecialChar,
            PasswordExpirationDays = policy.PasswordExpirationDays,
            AccessTokenMinutes = policy.AccessTokenMinutes,
            RefreshTokenDays = policy.RefreshTokenDays,
            TwoFactorMode = policy.TwoFactorMode.ToString(),
            OtpExpirationMinutes = policy.OtpExpirationMinutes,
            SingleDeviceEnforced = policy.SingleDeviceEnforced,
            CreatedAt = policy.CreatedAt,
            UpdatedAt = policy.UpdatedAt
        };
    }
}
