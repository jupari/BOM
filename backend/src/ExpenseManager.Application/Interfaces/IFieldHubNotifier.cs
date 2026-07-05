namespace ExpenseManager.Application.Interfaces;

public interface IFieldHubNotifier
{
    Task NotifyVisitCheckedIn(Guid companyId, Guid visitId, Guid agentId, decimal latitude, decimal longitude, DateTime checkedInAt, CancellationToken cancellationToken = default);
    Task NotifyVisitCheckedOut(Guid companyId, Guid visitId, Guid agentId, decimal latitude, decimal longitude, DateTime checkedOutAt, CancellationToken cancellationToken = default);
    Task NotifyVisitScheduled(Guid companyId, Guid agentId, Guid visitId, CancellationToken cancellationToken = default);
    Task NotifySessionStarted(Guid companyId, Guid agentId, Guid sessionId, decimal latitude, decimal longitude, DateTime startedAt, CancellationToken cancellationToken = default);
    Task NotifySessionEnded(Guid companyId, Guid agentId, Guid sessionId, DateTime endedAt, CancellationToken cancellationToken = default);
    Task NotifyLocationUpdated(Guid companyId, Guid agentId, decimal latitude, decimal longitude, DateTime recordedAt, CancellationToken cancellationToken = default);
}
