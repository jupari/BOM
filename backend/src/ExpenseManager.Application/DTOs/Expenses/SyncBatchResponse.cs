namespace ExpenseManager.Application.DTOs.Expenses;

public class SyncBatchResponse
{
    public int CreatedCount { get; set; }
    public int FailedCount { get; set; }
    public List<Guid> CreatedExpenseIds { get; set; } = new();
    public List<string> Errors { get; set; } = new();
}
