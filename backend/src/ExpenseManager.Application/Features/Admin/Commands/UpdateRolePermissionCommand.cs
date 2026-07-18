using MediatR;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Admin.Commands;

public record UpdateRolePermissionCommand(
    Guid CompanyId,
    UserRole Role,
    string Section,
    bool IsEnabled
) : IRequest<RolePermissionDto>;
