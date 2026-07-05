using MediatR;
using ExpenseManager.Application.DTOs.FieldSessions;
using ExpenseManager.Application.Features.FieldSessions.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.FieldSessions.Handlers;

public class GetActiveFieldSessionsHandler : IRequestHandler<GetActiveFieldSessionsQuery, List<FieldSessionResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetActiveFieldSessionsHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<FieldSessionResponse>> Handle(GetActiveFieldSessionsQuery request, CancellationToken cancellationToken)
    {
        var sessions = await _unitOfWork.FieldSessions.GetActiveByCompanyIdAsync(request.CompanyId, cancellationToken);

        var result = new List<FieldSessionResponse>();
        foreach (var session in sessions)
        {
            var lastPing = await _unitOfWork.LocationPings.GetLatestByAgentIdAsync(session.FieldAgentId, cancellationToken);
            result.Add(StartFieldSessionHandler.MapToResponse(
                session, session.FieldAgent?.Name ?? string.Empty,
                lastPing?.Latitude, lastPing?.Longitude, lastPing?.RecordedAt));
        }

        return result;
    }
}
