using MediatR;
using ExpenseManager.Application.DTOs.Visits;
using ExpenseManager.Application.Features.Visits.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Common;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Visits.Handlers;

public class CheckInHandler : IRequestHandler<CheckInCommand, VisitResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFieldHubNotifier _notifier;

    public CheckInHandler(IUnitOfWork unitOfWork, IFieldHubNotifier notifier)
    {
        _unitOfWork = unitOfWork;
        _notifier = notifier;
    }

    public async Task<VisitResponse> Handle(CheckInCommand request, CancellationToken cancellationToken)
    {
        var visit = await _unitOfWork.Visits.GetByIdAsync(request.VisitId, cancellationToken)
            ?? throw new InvalidOperationException("Visit not found");

        if (visit.FieldAgentId != request.FieldAgentId)
            throw new InvalidOperationException("Visit not found");

        if (visit.Status != VisitStatus.Planned)
            throw new InvalidOperationException("Visit is not in Planned status");

        visit.Status = VisitStatus.InProgress;
        visit.CheckInAt = DateTime.UtcNow;
        visit.CheckInLatitude = request.Latitude;
        visit.CheckInLongitude = request.Longitude;
        if (request.Notes != null) visit.Notes = request.Notes;
        visit.UpdatedAt = DateTime.UtcNow;

        if (visit.Customer?.Latitude != null && visit.Customer?.Longitude != null)
        {
            var distance = GeoUtils.HaversineDistanceMeters(
                request.Latitude, request.Longitude,
                visit.Customer.Latitude.Value, visit.Customer.Longitude.Value);
            visit.CheckInDistanceMeters = distance;
            visit.CheckInWithinGeofence = distance <= visit.GeofenceRadiusMeters;
        }

        var deadline = visit.ScheduledEnd ?? visit.ScheduledStart?.AddMinutes(30);
        visit.ComplianceStatus = deadline == null || visit.CheckInAt <= deadline
            ? VisitComplianceStatus.OnTime
            : VisitComplianceStatus.Late;

        _unitOfWork.Visits.Update(visit);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _notifier.NotifyVisitCheckedIn(
            visit.CompanyId, visit.Id, visit.FieldAgentId,
            request.Latitude, request.Longitude, visit.CheckInAt.Value, cancellationToken);

        return CreateVisitHandler.MapToResponse(
            visit,
            visit.Customer?.Name ?? string.Empty,
            visit.FieldAgent?.Name ?? string.Empty);
    }
}
