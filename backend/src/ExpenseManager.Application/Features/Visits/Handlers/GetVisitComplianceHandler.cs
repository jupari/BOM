using MediatR;
using ExpenseManager.Application.DTOs.Visits;
using ExpenseManager.Application.Features.Visits.Queries;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Visits.Handlers;

public class GetVisitComplianceHandler : IRequestHandler<GetVisitComplianceQuery, VisitComplianceSummaryResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetVisitComplianceHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<VisitComplianceSummaryResponse> Handle(GetVisitComplianceQuery request, CancellationToken cancellationToken)
    {
        var visits = await _unitOfWork.Visits.GetForComplianceAsync(
            request.CompanyId, request.AgentId, request.ProjectId, request.From, request.To, cancellationToken);

        var statuses = visits.ToDictionary(v => v.Id, v => CreateVisitHandler.EffectiveComplianceStatus(v));

        var total = visits.Count;
        var onTime = statuses.Values.Count(s => s == VisitComplianceStatus.OnTime);
        var late = statuses.Values.Count(s => s == VisitComplianceStatus.Late);
        var missed = statuses.Values.Count(s => s == VisitComplianceStatus.Missed);
        var pending = statuses.Values.Count(s => s == VisitComplianceStatus.Pending);
        var outOfArea = visits.Count(v => v.CheckInWithinGeofence == false);
        var completed = onTime + late;

        var byAgent = visits
            .GroupBy(v => new { v.FieldAgentId, Name = v.FieldAgent?.Name ?? string.Empty })
            .Select(g => new AgentComplianceResponse
            {
                AgentId = g.Key.FieldAgentId,
                AgentName = g.Key.Name,
                TotalVisits = g.Count(),
                OnTimeCount = g.Count(v => statuses[v.Id] == VisitComplianceStatus.OnTime),
                LateCount = g.Count(v => statuses[v.Id] == VisitComplianceStatus.Late),
                MissedCount = g.Count(v => statuses[v.Id] == VisitComplianceStatus.Missed)
            })
            .OrderByDescending(a => a.TotalVisits)
            .ToList();

        return new VisitComplianceSummaryResponse
        {
            TotalVisits = total,
            OnTimeCount = onTime,
            LateCount = late,
            MissedCount = missed,
            PendingCount = pending,
            OutOfAreaCount = outOfArea,
            CompletionRate = total > 0 ? Math.Round(completed * 100.0 / total, 1) : 0,
            OnTimeRate = completed > 0 ? Math.Round(onTime * 100.0 / completed, 1) : 0,
            ByAgent = byAgent
        };
    }
}
