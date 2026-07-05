using MediatR;
using ExpenseManager.Application.DTOs.Visits;

namespace ExpenseManager.Application.Features.Visits.Queries;

public class GetVisitComplianceQuery : IRequest<VisitComplianceSummaryResponse>
{
    public Guid CompanyId { get; set; }
    public Guid? AgentId { get; set; }
    public Guid? ProjectId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}
