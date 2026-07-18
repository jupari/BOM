using System.Security.Cryptography;
using MediatR;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Common;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Application.Services;
using BC = BCrypt.Net.BCrypt;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class ResetUserPasswordCommandHandler : IRequestHandler<ResetUserPasswordCommand, UserManagementResponse>
{
    private const string PasswordChars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%";

    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly IAuditService _auditService;

    public ResetUserPasswordCommandHandler(IUnitOfWork unitOfWork, IEmailService emailService, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _auditService = auditService;
    }

    public async Task<UserManagementResponse> Handle(ResetUserPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            throw new InvalidOperationException($"User {request.UserId} not found");
        }

        if (user.CompanyId != request.CompanyId)
        {
            throw new InvalidOperationException("You don't have permission to manage this user");
        }

        var tempPassword = GenerateTempPassword();

        user.PasswordHash = BC.HashPassword(tempPassword);
        user.MustChangePassword = true;
        user.PasswordChangedAt = DateTime.UtcNow;
        _unitOfWork.Users.Update(user);

        await AuthTokenIssuer.RevokeActiveTokensAsync(_unitOfWork, user.Id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var emailBody = EmailTemplateGenerator.PasswordResetByAdminTemplate(user.Name, tempPassword);
        _ = _emailService.SendAsync(user.Email, user.Name, "Tu contraseña fue restablecida", emailBody, cancellationToken);

        await _auditService.LogAsync(user.CompanyId, user.Id, user.Email, "PasswordResetByAdmin",
            entityType: "User", entityId: user.Id, cancellationToken: cancellationToken);

        return new UserManagementResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role.ToString(),
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            EnabledModules = AppModuleConverter.ToList(user.EnabledModules)
        };
    }

    private static string GenerateTempPassword()
    {
        var bytes = RandomNumberGenerator.GetBytes(12);
        var chars = new char[12];
        for (var i = 0; i < 12; i++)
        {
            chars[i] = PasswordChars[bytes[i] % PasswordChars.Length];
        }
        return new string(chars);
    }
}
