using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class LocationPingRepository : ILocationPingRepository
{
    private readonly ExpenseManagerDbContext _context;

    public LocationPingRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public void AddRange(IEnumerable<LocationPing> pings) => _context.LocationPings.AddRange(pings);

    public async Task<List<LocationPing>> GetTrackAsync(
        Guid companyId, Guid? agentId, Guid? sessionId, DateTime? from, DateTime? to,
        CancellationToken cancellationToken = default)
    {
        var query = _context.LocationPings.Where(p => p.CompanyId == companyId);

        if (agentId.HasValue)
            query = query.Where(p => p.FieldAgentId == agentId.Value);

        if (sessionId.HasValue)
            query = query.Where(p => p.FieldSessionId == sessionId.Value);

        if (from.HasValue)
            query = query.Where(p => p.RecordedAt >= from.Value);

        if (to.HasValue)
            query = query.Where(p => p.RecordedAt <= to.Value);

        return await query
            .OrderBy(p => p.RecordedAt)
            .Take(2000)
            .ToListAsync(cancellationToken);
    }

    public async Task<LocationPing?> GetLatestByAgentIdAsync(Guid agentId, CancellationToken cancellationToken = default)
    {
        return await _context.LocationPings
            .Where(p => p.FieldAgentId == agentId)
            .OrderByDescending(p => p.RecordedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
