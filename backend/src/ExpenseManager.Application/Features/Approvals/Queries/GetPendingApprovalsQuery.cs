using MediatR;
using ExpenseManager.Application.DTOs.Approvals;

namespace ExpenseManager.Application.Features.Approvals.Queries;

public class GetPendingApprovalsQuery : IRequest<List<PendingApprovalResponse>>
{
    public Guid CompanyId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
