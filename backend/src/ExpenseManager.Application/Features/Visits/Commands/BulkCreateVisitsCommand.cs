using MediatR;
using ExpenseManager.Application.DTOs.Visits;

namespace ExpenseManager.Application.Features.Visits.Commands;

public class BulkCreateVisitsCommand : IRequest<BulkCreateVisitsResponse>
{
    public Guid CompanyId { get; set; }
    public Guid AssignedByUserId { get; set; }
    public Guid? VisitProjectId { get; set; }
    public List<BulkVisitItem> Visits { get; set; } = new();
}
