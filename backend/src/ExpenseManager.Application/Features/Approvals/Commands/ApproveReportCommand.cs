using MediatR;
using ExpenseManager.Application.DTOs.Approvals;

namespace ExpenseManager.Application.Features.Approvals.Commands;

public class ApproveReportCommand : IRequest<ApprovalResponse>
{
    public Guid ReportId { get; set; }
    public Guid ApproverId { get; set; }
    public string? Comment { get; set; }
}
