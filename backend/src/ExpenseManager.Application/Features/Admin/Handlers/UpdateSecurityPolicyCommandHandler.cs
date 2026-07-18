using MediatR;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class UpdateSecurityPolicyCommandHandler : IRequestHandler<UpdateSecurityPolicyCommand, SecurityPolicyResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISecurityPolicyService _securityPolicyService;
    private readonly IAuditService _auditService;

    public UpdateSecurityPolicyCommandHandler(
        IUnitOfWork unitOfWork,
        ISecurityPolicyService securityPolicyService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _securityPolicyService = securityPolicyService;
        _auditService = auditService;
    }

    public async Task<SecurityPolicyResponse> Handle(UpdateSecurityPolicyCommand request, CancellationToken cancellationToken)
    {
        if (request.PasswordMinLength < 6)
        {
            throw new InvalidOperationException("La longitud mínima de contraseña debe ser al menos 6");
        }
        if (request.AccessTokenMinutes < 1 || request.AccessTokenMinutes > 1440)
        {
            throw new InvalidOperationException("El tiempo de expiración del token debe estar entre 1 y 1440 minutos");
        }
        if (request.RefreshTokenDays < 1 || request.RefreshTokenDays > 90)
        {
            throw new InvalidOperationException("La expiración del refresh token debe estar entre 1 y 90 días");
        }
        if (request.OtpExpirationMinutes < 1 || request.OtpExpirationMinutes > 60)
        {
            throw new InvalidOperationException("La expiración del código OTP debe estar entre 1 y 60 minutos");
        }
        if (!Enum.TryParse<TwoFactorMode>(request.TwoFactorMode, out var twoFactorMode))
        {
            throw new InvalidOperationException("Modo de 2FA inválido. Debe ser uno de: Disabled, NewDeviceOnly, AlwaysOn");
        }

        var policy = await _securityPolicyService.GetOrCreateAsync(request.CompanyId, cancellationToken);

        policy.PasswordMinLength = request.PasswordMinLength;
        policy.RequireUppercase = request.RequireUppercase;
        policy.RequireLowercase = request.RequireLowercase;
        policy.RequireDigit = request.RequireDigit;
        policy.RequireSpecialChar = request.RequireSpecialChar;
        policy.PasswordExpirationDays = request.PasswordExpirationDays;
        policy.AccessTokenMinutes = request.AccessTokenMinutes;
        policy.RefreshTokenDays = request.RefreshTokenDays;
        policy.TwoFactorMode = twoFactorMode;
        policy.OtpExpirationMinutes = request.OtpExpirationMinutes;
        policy.SingleDeviceEnforced = request.SingleDeviceEnforced;
        policy.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.SecurityPolicies.Update(policy);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(request.CompanyId, request.AdminId, request.AdminEmail, "SecurityPolicyUpdated",
            entityType: "SecurityPolicy", entityId: policy.Id, cancellationToken: cancellationToken);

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
