using MediatR;
using ExpenseManager.Application.DTOs.Visits;
using ExpenseManager.Application.Features.Visits.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Visits.Handlers;

public class CreateVisitHandler : IRequestHandler<CreateVisitCommand, VisitResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateVisitHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<VisitResponse> Handle(CreateVisitCommand request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw new InvalidOperationException("Customer not found");

        if (customer.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Customer not found");

        var agent = await _unitOfWork.Users.GetByIdAsync(request.FieldAgentId, cancellationToken)
            ?? throw new InvalidOperationException("Field agent not found");

        if (agent.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Field agent not found");

        if (request.VisitProjectId.HasValue)
        {
            var project = await _unitOfWork.VisitProjects.GetByIdAsync(request.VisitProjectId.Value, cancellationToken)
                ?? throw new InvalidOperationException("Visit project not found");
            if (project.CompanyId != request.CompanyId)
                throw new InvalidOperationException("Visit project not found");
        }

        var visit = new Visit
        {
            Id = Guid.NewGuid(),
            CustomerId = request.CustomerId,
            FieldAgentId = request.FieldAgentId,
            CompanyId = request.CompanyId,
            AssignedByUserId = request.AssignedByUserId,
            VisitProjectId = request.VisitProjectId,
            Status = VisitStatus.Planned,
            Notes = request.Notes,
            PlannedAt = request.PlannedAt.HasValue
                ? DateTime.SpecifyKind(request.PlannedAt.Value, DateTimeKind.Utc)
                : null,
            ScheduledStart = request.ScheduledStart.HasValue
                ? DateTime.SpecifyKind(request.ScheduledStart.Value, DateTimeKind.Utc)
                : null,
            ScheduledEnd = request.ScheduledEnd.HasValue
                ? DateTime.SpecifyKind(request.ScheduledEnd.Value, DateTimeKind.Utc)
                : null,
            CreatedAt = DateTime.UtcNow
        };
        visit.Customer = customer;
        visit.FieldAgent = agent;

        _unitOfWork.Visits.Add(visit);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponse(visit, customer.Name, agent.Name, string.Empty, null);
    }

    internal static VisitResponse MapToResponse(
        Visit visit, string customerName, string agentName,
        string? assignedByName = null, string? projectName = null) => new()
    {
        Id = visit.Id,
        CustomerId = visit.CustomerId,
        CustomerName = customerName,
        CustomerLatitude = visit.Customer?.Latitude,
        CustomerLongitude = visit.Customer?.Longitude,
        FieldAgentId = visit.FieldAgentId,
        FieldAgentName = agentName,
        Status = visit.Status.ToString(),
        Notes = visit.Notes,
        VisitProjectId = visit.VisitProjectId,
        VisitProjectName = projectName ?? visit.VisitProject?.Name,
        AssignedByUserId = visit.AssignedByUserId,
        AssignedByUserName = assignedByName ?? visit.AssignedByUser?.Name,
        ScheduledStart = visit.ScheduledStart,
        ScheduledEnd = visit.ScheduledEnd,
        GeofenceRadiusMeters = visit.GeofenceRadiusMeters,
        CheckInDistanceMeters = visit.CheckInDistanceMeters,
        CheckInWithinGeofence = visit.CheckInWithinGeofence,
        ComplianceStatus = EffectiveComplianceStatus(visit).ToString(),
        PlannedAt = visit.PlannedAt,
        CheckInAt = visit.CheckInAt,
        CheckInLatitude = visit.CheckInLatitude,
        CheckInLongitude = visit.CheckInLongitude,
        CheckOutAt = visit.CheckOutAt,
        CheckOutLatitude = visit.CheckOutLatitude,
        CheckOutLongitude = visit.CheckOutLongitude,
        CreatedAt = visit.CreatedAt,
        UpdatedAt = visit.UpdatedAt
    };

    /// <summary>
    /// Una visita Planned cuya ventana ya venció sin check-in se reporta como
    /// "Missed" en lectura, sin necesidad de un job en background que la persista.
    /// </summary>
    internal static VisitComplianceStatus EffectiveComplianceStatus(Visit visit)
    {
        if (visit.Status == VisitStatus.Planned)
        {
            var deadline = visit.ScheduledEnd ?? visit.ScheduledStart?.AddHours(4);
            if (deadline.HasValue && DateTime.UtcNow > deadline.Value)
                return VisitComplianceStatus.Missed;
            return VisitComplianceStatus.Pending;
        }
        return visit.ComplianceStatus;
    }
}
