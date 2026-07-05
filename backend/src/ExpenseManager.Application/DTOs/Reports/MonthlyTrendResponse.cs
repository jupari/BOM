namespace ExpenseManager.Application.DTOs.Reports;

public class MonthlyTrendResponse
{
    public string Month { get; set; } = string.Empty;
    public decimal Approved { get; set; }
    public decimal Pending { get; set; }
    public decimal Rejected { get; set; }
}
