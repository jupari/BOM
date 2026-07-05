namespace ExpenseManager.Application.DTOs.VisitProjects;

public class VisitProjectResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public Guid CreatedByUserId { get; set; }
    public string CreatedByUserName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class VisitProjectListResponse
{
    public List<VisitProjectResponse> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}

public class VisitProjectSummaryResponse
{
    public Guid ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public int TotalVisits { get; set; }
    public int PlannedCount { get; set; }
    public int InProgressCount { get; set; }
    public int CompletedCount { get; set; }
    public int CancelledCount { get; set; }
    public double CompletionRate { get; set; }
    public List<AgentProgressResponse> ByAgent { get; set; } = new();
}

public class AgentProgressResponse
{
    public Guid AgentId { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public int TotalVisits { get; set; }
    public int CompletedCount { get; set; }
}
