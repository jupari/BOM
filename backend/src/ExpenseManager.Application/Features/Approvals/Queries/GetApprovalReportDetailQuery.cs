using MediatR;
using ExpenseManager.Application.DTOs.Approvals;

namespace ExpenseManager.Application.Features.Approvals.Queries;

public class GetApprovalReportDetailQuery : IRequest<ReportDetailResponse?>
{
    public Guid ReportId { get; set; }
}
