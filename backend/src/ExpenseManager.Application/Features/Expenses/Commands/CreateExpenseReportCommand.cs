using MediatR;
using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Features.Expenses.Commands;

public class CreateExpenseReportCommand : IRequest<ExpenseReportResponse>
{
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime PeriodMonth { get; set; }
}
