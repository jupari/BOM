namespace ExpenseManager.Application.DTOs.Visits;

public class AssignVisitRequest
{
    public Guid? FieldAgentId { get; set; }
    public DateTime? ScheduledStart { get; set; }
    public DateTime? ScheduledEnd { get; set; }
    public Guid? VisitProjectId { get; set; }
    public string? Notes { get; set; }
}
