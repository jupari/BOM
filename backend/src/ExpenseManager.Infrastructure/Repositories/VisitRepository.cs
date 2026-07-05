using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class VisitRepository : IVisitRepository
{
    private readonly ExpenseManagerDbContext _context;

    public VisitRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<Visit?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Visits
            .Include(v => v.Customer)
            .Include(v => v.FieldAgent)
            .Include(v => v.VisitProject)
            .Include(v => v.AssignedByUser)
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }

    public async Task<(List<Visit> Items, int TotalCount)> GetByCompanyIdAsync(
        Guid companyId, int pageNumber, int pageSize,
        Guid? agentId = null, Guid? customerId = null, VisitStatus? status = null, Guid? projectId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Visits
            .Include(v => v.Customer)
            .Include(v => v.FieldAgent)
            .Include(v => v.VisitProject)
            .Include(v => v.AssignedByUser)
            .Where(v => v.CompanyId == companyId);

        if (agentId.HasValue)
            query = query.Where(v => v.FieldAgentId == agentId.Value);

        if (customerId.HasValue)
            query = query.Where(v => v.CustomerId == customerId.Value);

        if (status.HasValue)
            query = query.Where(v => v.Status == status.Value);

        if (projectId.HasValue)
            query = query.Where(v => v.VisitProjectId == projectId.Value);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(v => v.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<List<Visit>> GetLiveByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _context.Visits
            .Include(v => v.Customer)
            .Include(v => v.FieldAgent)
            .Where(v => v.CompanyId == companyId && v.Status == VisitStatus.InProgress)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Visit>> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        return await _context.Visits
            .Include(v => v.Customer)
            .Include(v => v.FieldAgent)
            .Where(v => v.VisitProjectId == projectId)
            .OrderBy(v => v.ScheduledStart ?? v.PlannedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Visit>> GetForComplianceAsync(
        Guid companyId, Guid? agentId, Guid? projectId, DateTime? from, DateTime? to,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Visits
            .Include(v => v.FieldAgent)
            .Where(v => v.CompanyId == companyId);

        if (agentId.HasValue)
            query = query.Where(v => v.FieldAgentId == agentId.Value);

        if (projectId.HasValue)
            query = query.Where(v => v.VisitProjectId == projectId.Value);

        if (from.HasValue)
            query = query.Where(v => (v.ScheduledStart ?? v.PlannedAt ?? v.CreatedAt) >= from.Value);

        if (to.HasValue)
            query = query.Where(v => (v.ScheduledStart ?? v.PlannedAt ?? v.CreatedAt) <= to.Value);

        return await query.ToListAsync(cancellationToken);
    }

    public void Add(Visit visit) => _context.Visits.Add(visit);
    public void AddRange(IEnumerable<Visit> visits) => _context.Visits.AddRange(visits);
    public void Update(Visit visit) => _context.Visits.Update(visit);
}
