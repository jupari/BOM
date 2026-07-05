using MediatR;
using ExpenseManager.Application.DTOs.FieldSessions;
using ExpenseManager.Application.Features.FieldSessions.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.FieldSessions.Handlers;

public class StartFieldSessionHandler : IRequestHandler<StartFieldSessionCommand, FieldSessionResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFieldHubNotifier _notifier;

    public StartFieldSessionHandler(IUnitOfWork unitOfWork, IFieldHubNotifier notifier)
    {
        _unitOfWork = unitOfWork;
        _notifier = notifier;
    }

    public async Task<FieldSessionResponse> Handle(StartFieldSessionCommand request, CancellationToken cancellationToken)
    {
        var existing = await _unitOfWork.FieldSessions.GetOpenByAgentIdAsync(request.FieldAgentId, cancellationToken);
        if (existing != null)
            throw new InvalidOperationException("Ya tienes una jornada activa. Ciérrala antes de iniciar otra.");

        var agent = await _unitOfWork.Users.GetByIdAsync(request.FieldAgentId, cancellationToken)
            ?? throw new InvalidOperationException("Agent not found");

        var session = new FieldSession
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            FieldAgentId = request.FieldAgentId,
            StartedAt = DateTime.UtcNow,
            StartLatitude = request.Latitude,
            StartLongitude = request.Longitude,
            Status = FieldSessionStatus.Open
        };

        _unitOfWork.FieldSessions.Add(session);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _notifier.NotifySessionStarted(
            request.CompanyId, request.FieldAgentId, session.Id,
            request.Latitude, request.Longitude, session.StartedAt, cancellationToken);

        return MapToResponse(session, agent.Name);
    }

    internal static FieldSessionResponse MapToResponse(
        FieldSession session, string agentName,
        decimal? lastLat = null, decimal? lastLng = null, DateTime? lastAt = null) => new()
    {
        Id = session.Id,
        FieldAgentId = session.FieldAgentId,
        FieldAgentName = agentName,
        StartedAt = session.StartedAt,
        StartLatitude = session.StartLatitude,
        StartLongitude = session.StartLongitude,
        EndedAt = session.EndedAt,
        EndLatitude = session.EndLatitude,
        EndLongitude = session.EndLongitude,
        Status = session.Status.ToString(),
        LastLatitude = lastLat,
        LastLongitude = lastLng,
        LastLocationAt = lastAt
    };
}
