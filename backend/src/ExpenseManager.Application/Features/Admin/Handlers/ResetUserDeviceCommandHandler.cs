using MediatR;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Common;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Application.Services;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class ResetUserDeviceCommandHandler : IRequestHandler<ResetUserDeviceCommand, UserManagementResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public ResetUserDeviceCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    public async Task<UserManagementResponse> Handle(ResetUserDeviceCommand request, CancellationToken cancellationToken)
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

        user.DeviceId = null;
        user.DeviceBoundAt = null;
        _unitOfWork.Users.Update(user);

        await AuthTokenIssuer.RevokeActiveTokensAsync(_unitOfWork, user.Id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(user.CompanyId, user.Id, user.Email, "DeviceReset",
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
}
