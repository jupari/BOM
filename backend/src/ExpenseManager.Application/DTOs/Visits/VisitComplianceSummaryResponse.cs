namespace ExpenseManager.Application.DTOs.Visits;

public class VisitComplianceSummaryResponse
{
    public int TotalVisits { get; set; }
    public int OnTimeCount { get; set; }
    public int LateCount { get; set; }
    public int MissedCount { get; set; }
    public int PendingCount { get; set; }
    public int OutOfAreaCount { get; set; }
    public double CompletionRate { get; set; }
    public double OnTimeRate { get; set; }
    public List<AgentComplianceResponse> ByAgent { get; set; } = new();
}

public class AgentComplianceResponse
{
    public Guid AgentId { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public int TotalVisits { get; set; }
    public int OnTimeCount { get; set; }
    public int LateCount { get; set; }
    public int MissedCount { get; set; }
}
