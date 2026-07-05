using MediatR;
using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Features.Expenses.Commands;

public class UpdateExpenseReportCommand : IRequest<ExpenseReportResponse>
{
    public Guid ReportId { get; set; }
    public Guid UserId { get; set; }
    public bool IsPrivileged { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime PeriodMonth { get; set; }
}
