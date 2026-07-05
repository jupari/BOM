using MediatR;
using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Features.Approvals.Commands;

public class AdminCloseReportCommand : IRequest<ExpenseReportResponse>
{
    public Guid ReportId { get; set; }
    public Guid AdminUserId { get; set; }
}
