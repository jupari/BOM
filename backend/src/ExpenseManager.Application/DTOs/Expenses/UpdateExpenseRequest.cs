namespace ExpenseManager.Application.DTOs.Expenses;

public class UpdateExpenseRequest
{
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "COP";
    public DateTime ExpenseDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal? KmTraveled { get; set; }
}
