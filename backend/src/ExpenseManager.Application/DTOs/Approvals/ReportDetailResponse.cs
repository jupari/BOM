namespace ExpenseManager.Application.DTOs.Approvals;

public class ReportDetailResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime PeriodMonth { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "COP";
    public DateTime CreatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public string? RejectionComment { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public List<ReportDetailExpenseResponse> Expenses { get; set; } = new();
}

public class ReportDetailExpenseResponse
{
    public Guid Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ReceiptUrl { get; set; }
    public bool PolicyViolation { get; set; }
    public string? ViolationMessage { get; set; }
}
