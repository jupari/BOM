using System.Security.Cryptography;
using MediatR;
using ExpenseManager.Application.Features.Auth.Commands;
using ExpenseManager.Application.DTOs.Auth;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Application.Services;
using ExpenseManager.Domain.Entities;
using BC = BCrypt.Net.BCrypt;

namespace ExpenseManager.Application.Features.Auth.Handlers;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    private readonly ISecurityPolicyService _securityPolicyService;
    private readonly IEmailService _emailService;
    private readonly IAuditService _auditService;

    public LoginCommandHandler(
        IUnitOfWork unitOfWork,
        ITokenService tokenService,
        ISecurityPolicyService securityPolicyService,
        IEmailService emailService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
        _securityPolicyService = securityPolicyService;
        _emailService = emailService;
        _auditService = auditService;
    }

    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken);

        if (user == null || !user.IsActive)
        {
            await _auditService.LogAsync(Guid.Empty, null, request.Email, "LoginFailed",
                details: "Usuario inexistente o inactivo", cancellationToken: cancellationToken);
            throw new InvalidOperationException("Invalid email or password");
        }

        var policy = await _securityPolicyService.GetOrCreateAsync(user.CompanyId, cancellationToken);

        if (!BC.Verify(request.Password, user.PasswordHash))
        {
            await _auditService.LogAsync(user.CompanyId, user.Id, user.Email, "LoginFailed",
                details: "Contraseña incorrecta", cancellationToken: cancellationToken);
            throw new InvalidOperationException("Invalid email or password");
        }

        var isMobile = request.ClientType == "mobile";
        var deviceKnown = isMobile && user.DeviceId != null && user.DeviceId == request.DeviceId;
        var deviceIsNew = isMobile && !deviceKnown;

        var require2fa = policy.TwoFactorMode == TwoFactorMode.AlwaysOn
            || (policy.TwoFactorMode == TwoFactorMode.NewDeviceOnly && deviceIsNew);

        if (require2fa)
        {
            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

            var otp = new EmailOtpCode
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                CodeHash = BC.HashPassword(code),
                Purpose = OtpPurpose.TwoFactorLogin,
                PendingDeviceId = request.DeviceId,
                ExpiresAt = DateTime.UtcNow.AddMinutes(policy.OtpExpirationMinutes)
            };

            _unitOfWork.EmailOtpCodes.Add(otp);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var emailBody = EmailTemplateGenerator.TwoFactorCodeTemplate(user.Name, code, policy.OtpExpirationMinutes);
            _ = _emailService.SendAsync(user.Email, user.Name, "Código de verificación", emailBody, cancellationToken);

            await _auditService.LogAsync(user.CompanyId, user.Id, user.Email, "TwoFactorChallenged",
                cancellationToken: cancellationToken);

            return new AuthResponse
            {
                RequiresTwoFactor = true,
                ChallengeId = otp.Id,
                UserId = user.Id,
                Email = user.Email,
                Name = user.Name,
                Role = user.Role.ToString()
            };
        }

        if (isMobile && user.DeviceId == null && request.DeviceId != null)
        {
            user.DeviceId = request.DeviceId;
            user.DeviceBoundAt = DateTime.UtcNow;
            _unitOfWork.Users.Update(user);
            await _auditService.LogAsync(user.CompanyId, user.Id, user.Email, "DeviceBound",
                cancellationToken: cancellationToken);
        }

        var response = await AuthTokenIssuer.IssueAsync(_unitOfWork, _tokenService, user, policy, cancellationToken);

        await _auditService.LogAsync(user.CompanyId, user.Id, user.Email, "Login", cancellationToken: cancellationToken);

        return response;
    }
}
