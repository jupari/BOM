using MediatR;
using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Features.Approvals.Commands;

public class ReopenReportCommand : IRequest<ExpenseReportResponse>
{
    public Guid ReportId { get; set; }
    public Guid UserId { get; set; }
}
