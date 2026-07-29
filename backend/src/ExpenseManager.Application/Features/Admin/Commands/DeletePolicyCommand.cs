using MediatR;

namespace ExpenseManager.Application.Features.Admin.Commands;

public class DeletePolicyCommand : IRequest<bool>
{
    public Guid PolicyId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid AdminUserId { get; set; }
    public string AdminEmail { get; set; } = string.Empty;
}
