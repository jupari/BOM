namespace ExpenseManager.Application.DTOs.Visits;

public class CreateVisitRequest
{
    public Guid CustomerId { get; set; }
    public Guid? FieldAgentId { get; set; }
    public Guid? VisitProjectId { get; set; }
    public string? Notes { get; set; }
    public DateTime? PlannedAt { get; set; }
    public DateTime? ScheduledStart { get; set; }
    public DateTime? ScheduledEnd { get; set; }
}
