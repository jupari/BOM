using MediatR;
using ExpenseManager.Application.DTOs.Visits;
using ExpenseManager.Application.Features.Visits.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Visits.Handlers;

public class AssignVisitHandler : IRequestHandler<AssignVisitCommand, VisitResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFieldHubNotifier _notifier;

    public AssignVisitHandler(IUnitOfWork unitOfWork, IFieldHubNotifier notifier)
    {
        _unitOfWork = unitOfWork;
        _notifier = notifier;
    }

    public async Task<VisitResponse> Handle(AssignVisitCommand request, CancellationToken cancellationToken)
    {
        var visit = await _unitOfWork.Visits.GetByIdAsync(request.VisitId, cancellationToken)
            ?? throw new InvalidOperationException("Visit not found");

        if (visit.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Visit not found");

        if (visit.Status != VisitStatus.Planned)
            throw new InvalidOperationException("Solo se pueden reprogramar visitas planificadas");

        var reassigned = false;

        if (request.FieldAgentId.HasValue && request.FieldAgentId.Value != visit.FieldAgentId)
        {
            var agent = await _unitOfWork.Users.GetByIdAsync(request.FieldAgentId.Value, cancellationToken)
                ?? throw new InvalidOperationException("Field agent not found");
            if (agent.CompanyId != request.CompanyId)
                throw new InvalidOperationException("Field agent not found");

            visit.FieldAgentId = request.FieldAgentId.Value;
            visit.FieldAgent = agent;
            reassigned = true;
        }

        if (request.VisitProjectId.HasValue)
        {
            var project = await _unitOfWork.VisitProjects.GetByIdAsync(request.VisitProjectId.Value, cancellationToken)
                ?? throw new InvalidOperationException("Visit project not found");
            if (project.CompanyId != request.CompanyId)
                throw new InvalidOperationException("Visit project not found");
            visit.VisitProjectId = request.VisitProjectId;
            visit.VisitProject = project;
        }

        if (request.ScheduledStart.HasValue)
        {
            visit.ScheduledStart = DateTime.SpecifyKind(request.ScheduledStart.Value, DateTimeKind.Utc);
            visit.PlannedAt = visit.ScheduledStart;
        }

        if (request.ScheduledEnd.HasValue)
            visit.ScheduledEnd = DateTime.SpecifyKind(request.ScheduledEnd.Value, DateTimeKind.Utc);

        if (request.Notes != null)
            visit.Notes = request.Notes;

        visit.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Visits.Update(visit);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (reassigned)
            await _notifier.NotifyVisitScheduled(visit.CompanyId, visit.FieldAgentId, visit.Id, cancellationToken);

        return CreateVisitHandler.MapToResponse(
            visit, visit.Customer?.Name ?? string.Empty, visit.FieldAgent?.Name ?? string.Empty);
    }
}
