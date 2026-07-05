namespace ExpenseManager.Application.DTOs.Reports;

public class SummaryStatsResponse
{
    public DateTime Month { get; set; }
    public decimal TotalExpenses { get; set; }
    public int ExpenseCount { get; set; }
    public Dictionary<string, decimal> CategoryTotals { get; set; } = new();
    public string TopCategory { get; set; } = string.Empty;
    public decimal TopCategoryAmount { get; set; }
    public int PendingApprovals { get; set; }
    public int ApprovedReports { get; set; }
    public int RejectedReports { get; set; }
    public decimal AverageExpense { get; set; }
}
