namespace ExpenseManager.Application.DTOs.Reports;

public class CategoryStatsResponse
{
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal Percentage { get; set; }
    public int ExpenseCount { get; set; }
}
