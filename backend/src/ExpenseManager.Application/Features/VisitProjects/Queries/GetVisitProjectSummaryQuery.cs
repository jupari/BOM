using MediatR;
using ExpenseManager.Application.DTOs.VisitProjects;

namespace ExpenseManager.Application.Features.VisitProjects.Queries;

public class GetVisitProjectSummaryQuery : IRequest<VisitProjectSummaryResponse>
{
    public Guid ProjectId { get; set; }
    public Guid CompanyId { get; set; }
}
