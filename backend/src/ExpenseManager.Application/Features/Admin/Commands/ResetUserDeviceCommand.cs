using MediatR;
using ExpenseManager.Application.DTOs.Admin;

namespace ExpenseManager.Application.Features.Admin.Commands;

public class ResetUserDeviceCommand : IRequest<UserManagementResponse>
{
    public Guid UserId { get; set; }
    public Guid CompanyId { get; set; }
}
