namespace ExpenseManager.Application.DTOs.Visits;

public class BulkCreateVisitsRequest
{
    public Guid? VisitProjectId { get; set; }
    public List<BulkVisitItem> Visits { get; set; } = new();
}

public class BulkVisitItem
{
    public Guid CustomerId { get; set; }
    public Guid FieldAgentId { get; set; }
    public string? Notes { get; set; }
    public DateTime? ScheduledStart { get; set; }
    public DateTime? ScheduledEnd { get; set; }
}

public class BulkCreateVisitsResponse
{
    public int CreatedCount { get; set; }
    public List<VisitResponse> Items { get; set; } = new();
}
