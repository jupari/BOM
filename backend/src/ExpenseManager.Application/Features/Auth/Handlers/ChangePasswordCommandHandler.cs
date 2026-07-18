using MediatR;
using ExpenseManager.Application.DTOs.Auth;
using ExpenseManager.Application.Features.Auth.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Application.Services;
using BC = BCrypt.Net.BCrypt;

namespace ExpenseManager.Application.Features.Auth.Handlers;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, AuthResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISecurityPolicyService _securityPolicyService;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly IAuditService _auditService;

    public ChangePasswordCommandHandler(
        IUnitOfWork unitOfWork,
        ISecurityPolicyService securityPolicyService,
        ITokenService tokenService,
        IEmailService emailService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _securityPolicyService = securityPolicyService;
        _tokenService = tokenService;
        _emailService = emailService;
        _auditService = auditService;
    }

    public async Task<AuthResponse> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            throw new InvalidOperationException("Usuario no encontrado");
        }

        if (!BC.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new InvalidOperationException("Contraseña actual incorrecta");
        }

        var policy = await _securityPolicyService.GetOrCreateAsync(user.CompanyId, cancellationToken);
        var errors = PasswordPolicyValidator.Validate(request.NewPassword, policy);
        if (errors.Count > 0)
        {
            throw new InvalidOperationException(string.Join("; ", errors));
        }

        user.PasswordHash = BC.HashPassword(request.NewPassword);
        user.PasswordChangedAt = DateTime.UtcNow;
        user.MustChangePassword = false;
        _unitOfWork.Users.Update(user);

        await AuthTokenIssuer.RevokeActiveTokensAsync(_unitOfWork, user.Id, cancellationToken);

        var authResponse = await AuthTokenIssuer.IssueAsync(_unitOfWork, _tokenService, user, policy, cancellationToken);

        var emailBody = EmailTemplateGenerator.PasswordChangedTemplate(user.Name);
        _ = _emailService.SendAsync(user.Email, user.Name, "Contraseña actualizada", emailBody, cancellationToken);

        await _auditService.LogAsync(user.CompanyId, user.Id, user.Email, "PasswordChanged", cancellationToken: cancellationToken);

        return authResponse;
    }
}
