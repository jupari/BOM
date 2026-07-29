namespace ExpenseManager.Application.DTOs.Expenses;

public class ExpenseReportListResponse
{
    public List<ExpenseReportResponse> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
