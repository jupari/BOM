using MediatR;
using ExpenseManager.Application.DTOs.VisitProjects;
using ExpenseManager.Application.Features.VisitProjects.Queries;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.VisitProjects.Handlers;

public class GetVisitProjectSummaryHandler : IRequestHandler<GetVisitProjectSummaryQuery, VisitProjectSummaryResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetVisitProjectSummaryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<VisitProjectSummaryResponse> Handle(GetVisitProjectSummaryQuery request, CancellationToken cancellationToken)
    {
        var project = await _unitOfWork.VisitProjects.GetByIdAsync(request.ProjectId, cancellationToken)
            ?? throw new InvalidOperationException("Project not found");

        if (project.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Project not found");

        var visits = await _unitOfWork.Visits.GetByProjectIdAsync(request.ProjectId, cancellationToken);

        var total = visits.Count;
        var completed = visits.Count(v => v.Status == VisitStatus.Completed);

        var byAgent = visits
            .GroupBy(v => new { v.FieldAgentId, Name = v.FieldAgent?.Name ?? string.Empty })
            .Select(g => new AgentProgressResponse
            {
                AgentId = g.Key.FieldAgentId,
                AgentName = g.Key.Name,
                TotalVisits = g.Count(),
                CompletedCount = g.Count(v => v.Status == VisitStatus.Completed)
            })
            .OrderByDescending(a => a.TotalVisits)
            .ToList();

        return new VisitProjectSummaryResponse
        {
            ProjectId = project.Id,
            ProjectName = project.Name,
            TotalVisits = total,
            PlannedCount = visits.Count(v => v.Status == VisitStatus.Planned),
            InProgressCount = visits.Count(v => v.Status == VisitStatus.InProgress),
            CompletedCount = completed,
            CancelledCount = visits.Count(v => v.Status == VisitStatus.Cancelled),
            CompletionRate = total > 0 ? Math.Round(completed * 100.0 / total, 1) : 0,
            ByAgent = byAgent
        };
    }
}
