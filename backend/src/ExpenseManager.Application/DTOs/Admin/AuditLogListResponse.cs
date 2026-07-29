namespace ExpenseManager.Application.DTOs.Admin;

public class AuditLogListResponse
{
    public List<AuditLogResponse> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
