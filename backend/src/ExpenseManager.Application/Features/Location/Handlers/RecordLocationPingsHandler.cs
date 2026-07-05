using MediatR;
using ExpenseManager.Application.Features.Location.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Location.Handlers;

public class RecordLocationPingsHandler : IRequestHandler<RecordLocationPingsCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFieldHubNotifier _notifier;

    public RecordLocationPingsHandler(IUnitOfWork unitOfWork, IFieldHubNotifier notifier)
    {
        _unitOfWork = unitOfWork;
        _notifier = notifier;
    }

    public async Task<Unit> Handle(RecordLocationPingsCommand request, CancellationToken cancellationToken)
    {
        if (request.Pings.Count == 0)
            return Unit.Value;

        var session = await _unitOfWork.FieldSessions.GetByIdAsync(request.FieldSessionId, cancellationToken)
            ?? throw new InvalidOperationException("Session not found");

        if (session.FieldAgentId != request.FieldAgentId || session.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Session not found");

        var now = DateTime.UtcNow;
        var pings = request.Pings.Select(p => new LocationPing
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            FieldAgentId = request.FieldAgentId,
            FieldSessionId = request.FieldSessionId,
            Latitude = p.Latitude,
            Longitude = p.Longitude,
            AccuracyMeters = p.AccuracyMeters,
            SpeedMps = p.SpeedMps,
            RecordedAt = DateTime.SpecifyKind(p.RecordedAt, DateTimeKind.Utc),
            ReceivedAt = now
        }).ToList();

        _unitOfWork.LocationPings.AddRange(pings);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var latest = pings.OrderByDescending(p => p.RecordedAt).First();
        await _notifier.NotifyLocationUpdated(
            request.CompanyId, request.FieldAgentId, latest.Latitude, latest.Longitude, latest.RecordedAt, cancellationToken);

        return Unit.Value;
    }
}
