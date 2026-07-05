namespace ExpenseManager.Domain.Entities;

public class SyncQueue
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string PayloadJson { get; set; } = string.Empty;
    public DateTime CreatedOfflineAt { get; set; }
    public DateTime? SyncedAt { get; set; }
}
