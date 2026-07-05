namespace ExpenseManager.Domain.Entities;

public class ExpenseReport
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string Title { get; set; } = string.Empty;
    public ExpenseReportStatus Status { get; set; } = ExpenseReportStatus.Draft;
    public DateTime PeriodMonth { get; set; }
    public DateTime SubmittedAt { get; set; }
    public string? RejectionComment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
}

public enum ExpenseReportStatus
{
    Draft = 0,
    Submitted = 1,
    Approved = 2,
    Rejected = 3
}
