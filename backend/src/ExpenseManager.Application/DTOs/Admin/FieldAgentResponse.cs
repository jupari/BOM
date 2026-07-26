namespace ExpenseManager.Application.DTOs.Admin;

public class FieldAgentResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Zone { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class FieldAgentListResponse
{
    public List<FieldAgentResponse> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}

public class CreateFieldAgentRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Zone { get; set; }
}

public class UpdateFieldAgentRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Zone { get; set; }
}
