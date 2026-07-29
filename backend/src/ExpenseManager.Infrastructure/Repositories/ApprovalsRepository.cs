using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Infrastructure.Persistence;

namespace ExpenseManager.Infrastructure.Repositories;

public class ApprovalsRepository : IApprovalsRepository
{
    private readonly ExpenseManagerDbContext _context;

    public ApprovalsRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<Approval?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Approvals
            .Include(a => a.Approver)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<List<Approval>> GetByReportIdAsync(Guid reportId, CancellationToken cancellationToken = default)
    {
        return await _context.Approvals
            .Include(a => a.Approver)
            .Where(a => a.ReportId == reportId)
            .OrderBy(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public void Add(Approval approval)
    {
        _context.Approvals.Add(approval);
    }

    public void Update(Approval approval)
    {
        _context.Approvals.Update(approval);
    }
}
