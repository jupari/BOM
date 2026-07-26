using MediatR;
using ExpenseManager.Application.DTOs.Customers;

namespace ExpenseManager.Application.Features.Customers.Queries;

public class GetCustomersQuery : IRequest<CustomerListResponse>
{
    public Guid CompanyId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public bool? IsActive { get; set; }
    public string? Zone { get; set; }
    public string? Name { get; set; }
    public string? DocumentNumber { get; set; }
    public string? Phone { get; set; }
    public string? AgentName { get; set; }
    public string? Type { get; set; }
}
