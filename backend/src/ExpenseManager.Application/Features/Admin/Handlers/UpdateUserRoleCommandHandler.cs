using MediatR;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Common;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class UpdateUserRoleCommandHandler : IRequestHandler<UpdateUserRoleCommand, UserManagementResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public UpdateUserRoleCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    public async Task<UserManagementResponse> Handle(UpdateUserRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            throw new InvalidOperationException($"User {request.UserId} not found");
        }

        if (user.CompanyId != request.CompanyId)
        {
            throw new InvalidOperationException("You don't have permission to update this user");
        }

        if (!Enum.TryParse<Domain.Entities.UserRole>(request.Role, out var roleEnum))
        {
            throw new InvalidOperationException($"Invalid role. Must be one of: Employee, Approver, Admin");
        }

        var previousRole = user.Role.ToString();
        user.Role = roleEnum;
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(user.CompanyId, user.Id, user.Email, "RoleChanged",
            entityType: "User", entityId: user.Id,
            details: $"{previousRole} -> {user.Role}", cancellationToken: cancellationToken);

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
