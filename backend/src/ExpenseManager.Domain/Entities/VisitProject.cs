namespace ExpenseManager.Domain.Entities;

public class VisitProject
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public VisitProjectStatus Status { get; set; } = VisitProjectStatus.Active;
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Company? Company { get; set; }
    public User? CreatedByUser { get; set; }
    public ICollection<Visit> Visits { get; set; } = new List<Visit>();
}

public enum VisitProjectStatus
{
    Active = 0,
    Completed = 1,
    Archived = 2
}
