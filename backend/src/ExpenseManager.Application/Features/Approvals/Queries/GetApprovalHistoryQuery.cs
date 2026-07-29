using MediatR;
using ExpenseManager.Application.DTOs.Approvals;

namespace ExpenseManager.Application.Features.Approvals.Queries;

public class GetApprovalHistoryQuery : IRequest<List<ApprovalResponse>>
{
    public Guid ReportId { get; set; }
}
