namespace ExpenseManager.Application.DTOs.Admin;

public class PolicyResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal MaxDailyAmount { get; set; }
    public decimal MaxPerExpense { get; set; }
    public decimal RequiresReceiptAbove { get; set; }
}
