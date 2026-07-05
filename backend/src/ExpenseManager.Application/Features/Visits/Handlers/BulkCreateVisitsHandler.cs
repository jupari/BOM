using MediatR;
using ExpenseManager.Application.DTOs.Visits;
using ExpenseManager.Application.Features.Visits.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Visits.Handlers;

public class BulkCreateVisitsHandler : IRequestHandler<BulkCreateVisitsCommand, BulkCreateVisitsResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFieldHubNotifier _notifier;

    public BulkCreateVisitsHandler(IUnitOfWork unitOfWork, IFieldHubNotifier notifier)
    {
        _unitOfWork = unitOfWork;
        _notifier = notifier;
    }

    public async Task<BulkCreateVisitsResponse> Handle(BulkCreateVisitsCommand request, CancellationToken cancellationToken)
    {
        if (request.Visits.Count == 0)
            throw new InvalidOperationException("Debe incluir al menos una visita");

        if (request.VisitProjectId.HasValue)
        {
            var project = await _unitOfWork.VisitProjects.GetByIdAsync(request.VisitProjectId.Value, cancellationToken)
                ?? throw new InvalidOperationException("Visit project not found");
            if (project.CompanyId != request.CompanyId)
                throw new InvalidOperationException("Visit project not found");
        }

        var customerCache = new Dictionary<Guid, Customer>();
        var agentCache = new Dictionary<Guid, User>();
        var visits = new List<Visit>();

        foreach (var item in request.Visits)
        {
            if (!customerCache.TryGetValue(item.CustomerId, out var customer))
            {
                customer = await _unitOfWork.Customers.GetByIdAsync(item.CustomerId, cancellationToken)
                    ?? throw new InvalidOperationException($"Customer {item.CustomerId} not found");
                if (customer.CompanyId != request.CompanyId)
                    throw new InvalidOperationException($"Customer {item.CustomerId} not found");
                customerCache[item.CustomerId] = customer;
            }

            if (!agentCache.TryGetValue(item.FieldAgentId, out var agent))
            {
                agent = await _unitOfWork.Users.GetByIdAsync(item.FieldAgentId, cancellationToken)
                    ?? throw new InvalidOperationException($"Field agent {item.FieldAgentId} not found");
                if (agent.CompanyId != request.CompanyId)
                    throw new InvalidOperationException($"Field agent {item.FieldAgentId} not found");
                agentCache[item.FieldAgentId] = agent;
            }

            var visit = new Visit
            {
                Id = Guid.NewGuid(),
                CustomerId = item.CustomerId,
                FieldAgentId = item.FieldAgentId,
                CompanyId = request.CompanyId,
                AssignedByUserId = request.AssignedByUserId,
                VisitProjectId = request.VisitProjectId,
                Status = VisitStatus.Planned,
                Notes = item.Notes,
                ScheduledStart = item.ScheduledStart.HasValue
                    ? DateTime.SpecifyKind(item.ScheduledStart.Value, DateTimeKind.Utc)
                    : null,
                ScheduledEnd = item.ScheduledEnd.HasValue
                    ? DateTime.SpecifyKind(item.ScheduledEnd.Value, DateTimeKind.Utc)
                    : null,
                PlannedAt = item.ScheduledStart.HasValue
                    ? DateTime.SpecifyKind(item.ScheduledStart.Value, DateTimeKind.Utc)
                    : null,
                CreatedAt = DateTime.UtcNow
            };
            visit.Customer = customer;
            visit.FieldAgent = agent;
            visits.Add(visit);
        }

        _unitOfWork.Visits.AddRange(visits);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        foreach (var visit in visits)
        {
            await _notifier.NotifyVisitScheduled(request.CompanyId, visit.FieldAgentId, visit.Id, cancellationToken);
        }

        var items = visits.Select(v => CreateVisitHandler.MapToResponse(
            v, customerCache[v.CustomerId].Name, agentCache[v.FieldAgentId].Name)).ToList();

        return new BulkCreateVisitsResponse { CreatedCount = visits.Count, Items = items };
    }
}
