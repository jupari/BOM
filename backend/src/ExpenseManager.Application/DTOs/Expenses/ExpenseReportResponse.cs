namespace ExpenseManager.Application.DTOs.Expenses;

public class ExpenseReportResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime PeriodMonth { get; set; }
    public int ExpenseCount { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public string? RejectionComment { get; set; }
    public bool IsActive { get; set; } = true;
    public List<ExpenseResponse> Expenses { get; set; } = new();
}
