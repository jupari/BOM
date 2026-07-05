namespace ExpenseManager.Application.DTOs.Expenses;

public class SyncExpenseRequest
{
    public Guid? ReportId { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "COP";
    public DateTime ExpenseDate { get; set; }
    public string? Description { get; set; }
    public decimal? KmTraveled { get; set; }
}
