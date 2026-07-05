using MediatR;
using ExpenseManager.Application.DTOs.Visits;

namespace ExpenseManager.Application.Features.Visits.Commands;

public class CreateVisitCommand : IRequest<VisitResponse>
{
    public Guid CompanyId { get; set; }
    public Guid FieldAgentId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid AssignedByUserId { get; set; }
    public Guid? VisitProjectId { get; set; }
    public string? Notes { get; set; }
    public DateTime? PlannedAt { get; set; }
    public DateTime? ScheduledStart { get; set; }
    public DateTime? ScheduledEnd { get; set; }
}
