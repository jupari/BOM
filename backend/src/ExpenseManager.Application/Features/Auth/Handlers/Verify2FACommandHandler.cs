using MediatR;
using ExpenseManager.Application.Features.Auth.Commands;
using ExpenseManager.Application.DTOs.Auth;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Application.Services;
using ExpenseManager.Domain.Entities;
using BC = BCrypt.Net.BCrypt;

namespace ExpenseManager.Application.Features.Auth.Handlers;

public class Verify2FACommandHandler : IRequestHandler<Verify2FACommand, AuthResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    private readonly ISecurityPolicyService _securityPolicyService;
    private readonly IAuditService _auditService;

    public Verify2FACommandHandler(
        IUnitOfWork unitOfWork,
        ITokenService tokenService,
        ISecurityPolicyService securityPolicyService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
        _securityPolicyService = securityPolicyService;
        _auditService = auditService;
    }

    public async Task<AuthResponse> Handle(Verify2FACommand request, CancellationToken cancellationToken)
    {
        var otp = await _unitOfWork.EmailOtpCodes.GetByIdAsync(request.ChallengeId, cancellationToken);

        if (otp == null || otp.Purpose != OtpPurpose.TwoFactorLogin || !otp.IsUsable)
        {
            throw new InvalidOperationException("Código inválido o expirado");
        }

        var user = otp.User ?? throw new InvalidOperationException("Usuario no encontrado");
        var policy = await _securityPolicyService.GetOrCreateAsync(user.CompanyId, cancellationToken);

        if (!BC.Verify(request.Code, otp.CodeHash))
        {
            otp.AttemptCount++;
            _unitOfWork.EmailOtpCodes.Update(otp);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _auditService.LogAsync(user.CompanyId, user.Id, user.Email, "TwoFactorFailed", cancellationToken: cancellationToken);
            throw new InvalidOperationException("Código inválido o expirado");
        }

        otp.ConsumedAt = DateTime.UtcNow;
        _unitOfWork.EmailOtpCodes.Update(otp);

        // Transferencia/vinculación de dispositivo único: revoca sesiones previas.
        user.DeviceId = otp.PendingDeviceId ?? user.DeviceId;
        user.DeviceBoundAt = DateTime.UtcNow;
        _unitOfWork.Users.Update(user);
        await AuthTokenIssuer.RevokeActiveTokensAsync(_unitOfWork, user.Id, cancellationToken);

        await _auditService.LogAsync(user.CompanyId, user.Id, user.Email, "DeviceBound", cancellationToken: cancellationToken);
        await _auditService.LogAsync(user.CompanyId, user.Id, user.Email, "TwoFactorVerified", cancellationToken: cancellationToken);

        var response = await AuthTokenIssuer.IssueAsync(_unitOfWork, _tokenService, user, policy, cancellationToken);

        await _auditService.LogAsync(user.CompanyId, user.Id, user.Email, "Login", cancellationToken: cancellationToken);

        return response;
    }
}
