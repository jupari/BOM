using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class VisitProjectRepository : IVisitProjectRepository
{
    private readonly ExpenseManagerDbContext _context;

    public VisitProjectRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<VisitProject?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.VisitProjects
            .Include(p => p.CreatedByUser)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<(List<VisitProject> Items, int TotalCount)> GetByCompanyIdAsync(
        Guid companyId, int pageNumber, int pageSize, VisitProjectStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.VisitProjects
            .Include(p => p.CreatedByUser)
            .Where(p => p.CompanyId == companyId);

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public void Add(VisitProject project) => _context.VisitProjects.Add(project);
    public void Update(VisitProject project) => _context.VisitProjects.Update(project);
    public void Remove(VisitProject project) => _context.VisitProjects.Remove(project);
}
