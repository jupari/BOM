namespace ExpenseManager.Application.DTOs.Admin;

public class UserListResponse
{
    public List<UserManagementResponse> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
