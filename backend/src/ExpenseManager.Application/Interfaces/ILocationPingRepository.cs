using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface ILocationPingRepository
{
    void AddRange(IEnumerable<LocationPing> pings);
    Task<List<LocationPing>> GetTrackAsync(
        Guid companyId, Guid? agentId, Guid? sessionId, DateTime? from, DateTime? to,
        CancellationToken cancellationToken = default);
    Task<LocationPing?> GetLatestByAgentIdAsync(Guid agentId, CancellationToken cancellationToken = default);
}
