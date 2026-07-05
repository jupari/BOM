namespace ExpenseManager.Domain.Entities;

public class Approval
{
    public Guid Id { get; set; }
    public Guid ReportId { get; set; }
    public ExpenseReport? Report { get; set; }
    public Guid ApproverId { get; set; }
    public User? Approver { get; set; }
    public ApprovalAction Action { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum ApprovalAction
{
    Approved = 0,
    Rejected = 1
}
