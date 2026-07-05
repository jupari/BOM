using Microsoft.AspNetCore.SignalR;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.API.Hubs;

namespace ExpenseManager.API.Services;

public class FieldHubNotifier : IFieldHubNotifier
{
    private readonly IHubContext<FieldHub> _hub;

    public FieldHubNotifier(IHubContext<FieldHub> hub)
    {
        _hub = hub;
    }

    public async Task NotifyVisitCheckedIn(Guid companyId, Guid visitId, Guid agentId, decimal latitude, decimal longitude, DateTime checkedInAt, CancellationToken cancellationToken = default)
    {
        await _hub.Clients.Group($"company-{companyId}")
            .SendAsync("VisitCheckedIn", visitId, agentId, latitude, longitude, checkedInAt, cancellationToken);
    }

    public async Task NotifyVisitCheckedOut(Guid companyId, Guid visitId, Guid agentId, decimal latitude, decimal longitude, DateTime checkedOutAt, CancellationToken cancellationToken = default)
    {
        await _hub.Clients.Group($"company-{companyId}")
            .SendAsync("VisitCheckedOut", visitId, agentId, latitude, longitude, checkedOutAt, cancellationToken);
    }

    public async Task NotifyVisitScheduled(Guid companyId, Guid agentId, Guid visitId, CancellationToken cancellationToken = default)
    {
        await _hub.Clients.Group($"user-{agentId}")
            .SendAsync("VisitScheduled", visitId, cancellationToken);
        await _hub.Clients.Group($"company-{companyId}")
            .SendAsync("VisitScheduled", visitId, cancellationToken);
    }

    public async Task NotifySessionStarted(Guid companyId, Guid agentId, Guid sessionId, decimal latitude, decimal longitude, DateTime startedAt, CancellationToken cancellationToken = default)
    {
        await _hub.Clients.Group($"company-{companyId}")
            .SendAsync("SessionStarted", sessionId, agentId, latitude, longitude, startedAt, cancellationToken);
    }

    public async Task NotifySessionEnded(Guid companyId, Guid agentId, Guid sessionId, DateTime endedAt, CancellationToken cancellationToken = default)
    {
        await _hub.Clients.Group($"company-{companyId}")
            .SendAsync("SessionEnded", sessionId, agentId, endedAt, cancellationToken);
    }

    public async Task NotifyLocationUpdated(Guid companyId, Guid agentId, decimal latitude, decimal longitude, DateTime recordedAt, CancellationToken cancellationToken = default)
    {
        await _hub.Clients.Group($"company-{companyId}")
            .SendAsync("AgentLocationUpdated", agentId, latitude, longitude, recordedAt, cancellationToken);
    }
}
