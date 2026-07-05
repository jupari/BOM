namespace ExpenseManager.Application.DTOs.Visits;

public class VisitListResponse
{
    public List<VisitResponse> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
