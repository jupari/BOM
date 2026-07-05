using MediatR;
using ExpenseManager.Application.DTOs.Visits;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Visits.Queries;

public class GetVisitsQuery : IRequest<VisitListResponse>
{
    public Guid CompanyId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public Guid? AgentId { get; set; }
    public Guid? CustomerId { get; set; }
    public VisitStatus? Status { get; set; }
    public Guid? ProjectId { get; set; }
}
