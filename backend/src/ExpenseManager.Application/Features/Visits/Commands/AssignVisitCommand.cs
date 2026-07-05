using MediatR;
using ExpenseManager.Application.DTOs.Visits;

namespace ExpenseManager.Application.Features.Visits.Commands;

public class AssignVisitCommand : IRequest<VisitResponse>
{
    public Guid VisitId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid? FieldAgentId { get; set; }
    public DateTime? ScheduledStart { get; set; }
    public DateTime? ScheduledEnd { get; set; }
    public Guid? VisitProjectId { get; set; }
    public string? Notes { get; set; }
}
