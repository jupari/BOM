namespace ExpenseManager.Application.DTOs.Admin;

public class UpdatePolicyRequest
{
    public string Category { get; set; } = string.Empty;
    public decimal MaxDailyAmount { get; set; }
    public decimal MaxPerExpense { get; set; }
    public decimal RequiresReceiptAbove { get; set; }
}
