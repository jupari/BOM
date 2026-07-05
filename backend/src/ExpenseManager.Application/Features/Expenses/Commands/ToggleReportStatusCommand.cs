using MediatR;
using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Features.Expenses.Commands;

public class ToggleReportStatusCommand : IRequest<ExpenseReportResponse>
{
    public Guid ReportId { get; set; }
    public Guid UserId { get; set; }
    public bool IsPrivileged { get; set; }
    public bool IsActive { get; set; }
}
