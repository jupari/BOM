using MediatR;
using ExpenseManager.Application.DTOs.Admin;

namespace ExpenseManager.Application.Features.Admin.Queries;

public record GetRolePermissionsQuery(Guid CompanyId) : IRequest<RolePermissionsResponse>;
