namespace ExpenseManager.Application.DTOs.Customers;

public class CustomerListResponse
{
    public List<CustomerResponse> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
