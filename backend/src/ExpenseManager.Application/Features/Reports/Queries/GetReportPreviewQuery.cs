using MediatR;
using ExpenseManager.Application.DTOs.Reports;

namespace ExpenseManager.Application.Features.Reports.Queries;

public class GetReportPreviewQuery : IRequest<ReportPreviewResponse>
{
    public Guid? EmployeeId { get; set; }
    public Guid CompanyId { get; set; }
    public DateTime Month { get; set; }
    public string? EmployeeName { get; set; }
}
