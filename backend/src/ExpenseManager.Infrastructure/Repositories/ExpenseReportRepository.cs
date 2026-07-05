using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class ExpenseReportRepository : IExpenseReportRepository
{
    private readonly ExpenseManagerDbContext _context;

    public ExpenseReportRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<ExpenseReport?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.ExpenseReports
            .Include(r => r.Expenses)
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<List<ExpenseReport>> GetByUserIdAsync(Guid userId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _context.ExpenseReports
            .Where(r => r.UserId == userId)
            .Include(r => r.Expenses)
            .Include(r => r.User)
            .OrderByDescending(r => r.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ExpenseReport>> GetPendingByCompanyIdAsync(Guid companyId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _context.ExpenseReports
            .Where(r => r.Status == ExpenseReportStatus.Submitted && r.User != null && r.User.CompanyId == companyId)
            .Include(r => r.User)
            .Include(r => r.Expenses)
            .OrderByDescending(r => r.SubmittedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ExpenseReport>> GetAllByCompanyIdAsync(Guid companyId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _context.ExpenseReports
            .Where(r => r.User != null && r.User.CompanyId == companyId)
            .Include(r => r.User)
            .Include(r => r.Expenses)
            .OrderByDescending(r => r.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public void Add(ExpenseReport report)
    {
        _context.ExpenseReports.Add(report);
    }

    public void Update(ExpenseReport report)
    {
        _context.ExpenseReports.Update(report);
    }
}
