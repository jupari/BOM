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
        CancellationToken cancellationToken = default)
    {
        var query = _context.AuditLogs.Where(l => l.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(action))
        {
            query = query.Where(l => l.Action == action);
        }

        if (from.HasValue)
        {
            query = query.Where(l => l.CreatedAt >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(l => l.CreatedAt <= to.Value);
        }

        return await query
            .OrderByDescending(l => l.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }
}
