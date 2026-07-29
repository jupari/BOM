using MediatR;
using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Features.Expenses.Queries;

public class GetExpensesListQuery : IRequest<ExpenseListResponse>
{
    public Guid? UserId { get; set; }
    public Guid CompanyId { get; set; }
    public bool IsPrivileged { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Search { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Categories { get; set; }
    public string? Statuses { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
    public Guid? EmployeeId { get; set; }
    public bool? PolicyViolationOnly { get; set; }
    public string SortBy { get; set; } = "date";
    public string SortOrder { get; set; } = "desc";
}
