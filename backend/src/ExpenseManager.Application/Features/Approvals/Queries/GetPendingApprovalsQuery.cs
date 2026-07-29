using MediatR;
using ExpenseManager.Application.DTOs.Approvals;

namespace ExpenseManager.Application.Features.Approvals.Queries;

public class GetPendingApprovalsQuery : IRequest<PendingApprovalListResponse>
{
    public Guid CompanyId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Search { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? SortBy { get; set; }
    public string? SortOrder { get; set; }
}
