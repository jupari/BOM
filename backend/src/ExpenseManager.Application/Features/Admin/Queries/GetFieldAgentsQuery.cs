using MediatR;
using ExpenseManager.Application.DTOs.Admin;

namespace ExpenseManager.Application.Features.Admin.Queries;

public class GetFieldAgentsQuery : IRequest<FieldAgentListResponse>
{
    public Guid CompanyId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Zone { get; set; }
    public bool? IsActive { get; set; }
}
