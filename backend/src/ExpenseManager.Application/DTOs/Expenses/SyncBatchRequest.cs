namespace ExpenseManager.Application.DTOs.Expenses;

public class SyncBatchRequest
{
    public List<SyncExpenseRequest> Expenses { get; set; } = new();
}
