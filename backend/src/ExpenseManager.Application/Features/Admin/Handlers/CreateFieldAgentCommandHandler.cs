using System.Security.Cryptography;
using MediatR;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Common;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Application.Services;
using ExpenseManager.Domain.Entities;
using BC = BCrypt.Net.BCrypt;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class CreateFieldAgentCommandHandler : IRequestHandler<CreateFieldAgentCommand, FieldAgentResponse>
{
    private const string PasswordChars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%";

    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly IAuditService _auditService;

    public CreateFieldAgentCommandHandler(IUnitOfWork unitOfWork, IEmailService emailService, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _auditService = auditService;
    }

    public async Task<FieldAgentResponse> Handle(CreateFieldAgentCommand request, CancellationToken cancellationToken)
    {
        PersonFieldValidator.ValidateName(request.Name, "El nombre");
        PersonFieldValidator.ValidateEmail(request.Email);
        PersonFieldValidator.ValidatePhone(request.Phone);

        var existingUser = await _unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser != null)
        {
            throw new InvalidOperationException($"Ya existe un usuario con el email {request.Email}");
        }

        var company = await _unitOfWork.Companies.GetByIdAsync(request.CompanyId, cancellationToken);
        if (company == null)
        {
            throw new InvalidOperationException("Empresa no encontrada");
        }

        var tempPassword = GenerateTempPassword();

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            Phone = request.Phone,
            Zone = request.Zone,
            PasswordHash = BC.HashPassword(tempPassword),
            CompanyId = request.CompanyId,
            Role = UserRole.FieldAgent,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _unitOfWork.Users.Add(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var emailBody = EmailTemplateGenerator.InviteUserTemplate(user.Name, company.Name, user.Email, tempPassword);
        _ = _emailService.SendAsync(user.Email, user.Name, "Invitación a ExpenseManager", emailBody, cancellationToken);

        await _auditService.LogAsync(user.CompanyId, user.Id, user.Email, "FieldAgentCreated",
            entityType: "User", entityId: user.Id, cancellationToken: cancellationToken);

        return MapToResponse(user);
    }

    internal static FieldAgentResponse MapToResponse(User user) => new()
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email,
        Phone = user.Phone,
        Zone = user.Zone,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt
    };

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
