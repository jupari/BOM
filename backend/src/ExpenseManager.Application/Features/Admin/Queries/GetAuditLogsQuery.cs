using MediatR;
using ExpenseManager.Application.DTOs.Admin;

namespace ExpenseManager.Application.Features.Admin.Queries;

public class GetAuditLogsQuery : IRequest<AuditLogListResponse>
{
    public Guid CompanyId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Action { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public string? EntityType { get; set; }
    public Guid? EntityId { get; set; }
    public string? UserEmail { get; set; }
    public string? DetailsSearch { get; set; }
}
