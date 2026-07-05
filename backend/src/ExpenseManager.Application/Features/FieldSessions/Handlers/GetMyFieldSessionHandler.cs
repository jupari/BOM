using MediatR;
using ExpenseManager.Application.DTOs.FieldSessions;
using ExpenseManager.Application.Features.FieldSessions.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.FieldSessions.Handlers;

public class GetMyFieldSessionHandler : IRequestHandler<GetMyFieldSessionQuery, FieldSessionResponse?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetMyFieldSessionHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<FieldSessionResponse?> Handle(GetMyFieldSessionQuery request, CancellationToken cancellationToken)
    {
        var session = await _unitOfWork.FieldSessions.GetOpenByAgentIdAsync(request.FieldAgentId, cancellationToken);
        if (session == null) return null;

        return StartFieldSessionHandler.MapToResponse(session, session.FieldAgent?.Name ?? string.Empty);
    }
}
