using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class FieldSessionRepository : IFieldSessionRepository
{
    private readonly ExpenseManagerDbContext _context;

    public FieldSessionRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<FieldSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.FieldSessions
            .Include(s => s.FieldAgent)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<FieldSession?> GetOpenByAgentIdAsync(Guid agentId, CancellationToken cancellationToken = default)
    {
        return await _context.FieldSessions
            .Include(s => s.FieldAgent)
            .Where(s => s.FieldAgentId == agentId && s.Status == FieldSessionStatus.Open)
            .OrderByDescending(s => s.StartedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<FieldSession>> GetActiveByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _context.FieldSessions
            .Include(s => s.FieldAgent)
            .Where(s => s.CompanyId == companyId && s.Status == FieldSessionStatus.Open)
            .OrderByDescending(s => s.StartedAt)
            .ToListAsync(cancellationToken);
    }

    public void Add(FieldSession session) => _context.FieldSessions.Add(session);
    public void Update(FieldSession session) => _context.FieldSessions.Update(session);
}
