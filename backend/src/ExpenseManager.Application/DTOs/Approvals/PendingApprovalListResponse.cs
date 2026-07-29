namespace ExpenseManager.Application.DTOs.Approvals;

public class PendingApprovalListResponse
{
    public List<PendingApprovalResponse> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
