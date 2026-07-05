using MediatR;
using ExpenseManager.Application.DTOs.Admin;

namespace ExpenseManager.Application.Features.Admin.Commands;

public class UpdateUserRoleCommand : IRequest<UserManagementResponse>
{
    public Guid UserId { get; set; }
    public Guid CompanyId { get; set; }
    public string Role { get; set; } = string.Empty;
}
