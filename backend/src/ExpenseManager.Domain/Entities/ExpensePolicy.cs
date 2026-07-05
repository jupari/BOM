namespace ExpenseManager.Domain.Entities;

public class ExpensePolicy
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Company? Company { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal MaxDailyAmount { get; set; }
    public decimal MaxPerExpense { get; set; }
    public decimal RequiresReceiptAbove { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
