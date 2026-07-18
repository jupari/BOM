using MediatR;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class UpdateRolePermissionCommandHandler : IRequestHandler<UpdateRolePermissionCommand, RolePermissionDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateRolePermissionCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<RolePermissionDto> Handle(UpdateRolePermissionCommand request, CancellationToken cancellationToken)
    {
        var existing = await _unitOfWork.RolePermissions.GetAsync(
            request.CompanyId, request.Role, request.Section, cancellationToken);

        if (existing is null)
        {
            existing = new RolePermission
            {
                Id = Guid.NewGuid(),
                CompanyId = request.CompanyId,
                Role = request.Role,
                Section = request.Section,
                IsEnabled = request.IsEnabled,
                UpdatedAt = DateTime.UtcNow
            };
            _unitOfWork.RolePermissions.Add(existing);
        }
        else
        {
            existing.IsEnabled = request.IsEnabled;
            existing.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.RolePermissions.Update(existing);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new RolePermissionDto
        {
            Role = existing.Role.ToString(),
            Section = existing.Section,
            IsEnabled = existing.IsEnabled
        };
    }
}
