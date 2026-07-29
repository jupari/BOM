using MediatR;
using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Features.Expenses.Queries;

public class GetMyReportsQuery : IRequest<ExpenseReportListResponse>
{
    public Guid UserId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
