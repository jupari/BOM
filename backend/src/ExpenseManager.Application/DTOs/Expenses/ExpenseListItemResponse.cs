namespace ExpenseManager.Application.DTOs.Expenses;

public class ExpenseListItemResponse
{
    public Guid Id { get; set; }
    public Guid ReportId { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ReceiptUrl { get; set; }
    public decimal? KmTraveled { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string ReportStatus { get; set; } = string.Empty;
    public bool PolicyViolation { get; set; }
    public string? ViolationMessage { get; set; }
}

public class ExpenseListResponse
{
    public List<ExpenseListItemResponse> Items { get; set; } = new();
    public int TotalCount { get; set; }
}
