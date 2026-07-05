namespace ExpenseManager.Application.DTOs.Reports;

public class ReportPreviewResponse
{
    public string Month { get; set; } = string.Empty;
    public int Year { get; set; }
    public string? EmployeeName { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "COP";
    public List<CategorySummaryDto> Categories { get; set; } = new();
    public int ExpenseCount { get; set; }
}

public class CategorySummaryDto
{
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "COP";
    public decimal Percentage { get; set; }
    public int ExpenseCount { get; set; }
}
