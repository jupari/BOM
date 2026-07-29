using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Infrastructure.Persistence;

namespace ExpenseManager.Infrastructure.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly ExpenseManagerDbContext _context;

    public AuditLogRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public void Add(AuditLog log)
    {
        _context.AuditLogs.Add(log);
    }

    public async Task<List<AuditLog>> GetByCompanyAsync(
        Guid companyId,
        int pageNumber,
        int pageSize,
        string? action = null,
        DateTime? from = null,
        DateTime? to = null,
        string? entityType = null,
        Guid? entityId = null,
        string? userEmail = null,
        string? detailsSearch = null,
        CancellationToken cancellationToken = default)
    {
        var query = Filter(companyId, action, from, to, entityType, entityId, userEmail, detailsSearch);

        return await query
            .OrderByDescending(l => l.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountByCompanyAsync(
        Guid companyId,
        string? action = null,
        DateTime? from = null,
        DateTime? to = null,
        string? entityType = null,
        Guid? entityId = null,
        string? userEmail = null,
        string? detailsSearch = null,
        CancellationToken cancellationToken = default)
    {
        return await Filter(companyId, action, from, to, entityType, entityId, userEmail, detailsSearch)
            .CountAsync(cancellationToken);
    }

    public async Task<List<string>> GetDistinctActionsAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _context.AuditLogs
            .Where(l => l.CompanyId == companyId)
            .Select(l => l.Action)
            .Distinct()
            .OrderBy(a => a)
            .ToListAsync(cancellationToken);
    }

    private IQueryable<AuditLog> Filter(
        Guid companyId, string? action, DateTime? from, DateTime? to,
        string? entityType, Guid? entityId, string? userEmail, string? detailsSearch)
    {
        var query = _context.AuditLogs.Where(l => l.CompanyId == companyId);

        // Case-insensitive Contains instead of exact match — the old filter required
        // the caller to know the precise casing of an action string.
        if (!string.IsNullOrWhiteSpace(action))
        {
            query = query.Where(l => l.Action.ToLower().Contains(action.ToLower()));
        }

        if (from.HasValue)
        {
            query = query.Where(l => l.CreatedAt >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(l => l.CreatedAt <= to.Value);
        }

        if (!string.IsNullOrWhiteSpace(entityType))
        {
            query = query.Where(l => l.EntityType != null && l.EntityType.ToLower() == entityType.ToLower());
        }

        if (entityId.HasValue)
        {
            query = query.Where(l => l.EntityId == entityId.Value);
        }

        if (!string.IsNullOrWhiteSpace(userEmail))
        {
            query = query.Where(l => l.UserEmail.ToLower().Contains(userEmail.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(detailsSearch))
        {
            query = query.Where(l => l.Details != null && l.Details.ToLower().Contains(detailsSearch.ToLower()));
        }

        return query;
    }
}
