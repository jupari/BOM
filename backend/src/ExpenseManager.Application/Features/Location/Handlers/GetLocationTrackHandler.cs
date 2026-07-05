using MediatR;
using ExpenseManager.Application.DTOs.Location;
using ExpenseManager.Application.Features.Location.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Location.Handlers;

public class GetLocationTrackHandler : IRequestHandler<GetLocationTrackQuery, LocationTrackResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetLocationTrackHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<LocationTrackResponse> Handle(GetLocationTrackQuery request, CancellationToken cancellationToken)
    {
        var agent = await _unitOfWork.Users.GetByIdAsync(request.AgentId, cancellationToken)
            ?? throw new InvalidOperationException("Agent not found");

        if (agent.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Agent not found");

        var pings = await _unitOfWork.LocationPings.GetTrackAsync(
            request.CompanyId, request.AgentId, request.SessionId, request.From, request.To, cancellationToken);

        return new LocationTrackResponse
        {
            AgentId = agent.Id,
            AgentName = agent.Name,
            Points = pings.Select(p => new LocationTrackPointResponse
            {
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                RecordedAt = p.RecordedAt
            }).ToList()
        };
    }
}
