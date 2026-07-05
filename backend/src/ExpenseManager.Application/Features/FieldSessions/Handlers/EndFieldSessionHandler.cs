using MediatR;
using ExpenseManager.Application.DTOs.FieldSessions;
using ExpenseManager.Application.Features.FieldSessions.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.FieldSessions.Handlers;

public class EndFieldSessionHandler : IRequestHandler<EndFieldSessionCommand, FieldSessionResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFieldHubNotifier _notifier;

    public EndFieldSessionHandler(IUnitOfWork unitOfWork, IFieldHubNotifier notifier)
    {
        _unitOfWork = unitOfWork;
        _notifier = notifier;
    }

    public async Task<FieldSessionResponse> Handle(EndFieldSessionCommand request, CancellationToken cancellationToken)
    {
        var session = await _unitOfWork.FieldSessions.GetByIdAsync(request.SessionId, cancellationToken)
            ?? throw new InvalidOperationException("Session not found");

        if (session.FieldAgentId != request.FieldAgentId)
            throw new InvalidOperationException("Session not found");

        if (session.Status != FieldSessionStatus.Open)
            throw new InvalidOperationException("La jornada ya está cerrada");

        session.Status = FieldSessionStatus.Closed;
        session.EndedAt = DateTime.UtcNow;
        session.EndLatitude = request.Latitude;
        session.EndLongitude = request.Longitude;

        _unitOfWork.FieldSessions.Update(session);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _notifier.NotifySessionEnded(
            session.CompanyId, session.FieldAgentId, session.Id, session.EndedAt.Value, cancellationToken);

        return StartFieldSessionHandler.MapToResponse(session, session.FieldAgent?.Name ?? string.Empty);
    }
}
