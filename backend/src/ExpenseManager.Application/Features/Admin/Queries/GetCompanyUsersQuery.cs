using MediatR;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Admin.Queries;

public class GetCompanyUsersQuery : IRequest<UserListResponse>
{
    public Guid CompanyId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public UserRole? Role { get; set; }
    public string? Search { get; set; }
    public bool? IsActive { get; set; }
}
