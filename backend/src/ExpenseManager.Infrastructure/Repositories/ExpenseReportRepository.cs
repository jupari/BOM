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

    public async Task<List<ExpenseReport>> GetPendingByCompanyIdAsync(
        Guid companyId, int pageNumber, int pageSize,
        string? search = null, DateTime? startDate = null, DateTime? endDate = null,
        string? sortBy = null, string? sortOrder = null,
        CancellationToken cancellationToken = default)
    {
        var query = FilterPending(companyId, search, startDate, endDate);

        var ascending = string.Equals(sortOrder, "asc", StringComparison.OrdinalIgnoreCase);
        query = string.Equals(sortBy, "amount", StringComparison.OrdinalIgnoreCase)
            ? (ascending
                ? query.OrderBy(r => r.Expenses.Sum(e => e.Amount))
                : query.OrderByDescending(r => r.Expenses.Sum(e => e.Amount)))
            : (ascending
                ? query.OrderBy(r => r.SubmittedAt)
                : query.OrderByDescending(r => r.SubmittedAt));

        return await query
            .Include(r => r.User)
            .Include(r => r.Expenses)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    private IQueryable<ExpenseReport> FilterPending(Guid companyId, string? search, DateTime? startDate, DateTime? endDate)
    {
        var query = _context.ExpenseReports
            .Where(r => r.Status == ExpenseReportStatus.Submitted && r.User != null && r.User.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(r => r.User != null &&
                (r.User.Name.ToLower().Contains(term) || r.User.Email.ToLower().Contains(term)));
        }

        if (startDate.HasValue)
        {
            query = query.Where(r => r.SubmittedAt >= startDate.Value.Date);
        }

        if (endDate.HasValue)
        {
            var exclusiveEnd = endDate.Value.Date.AddDays(1);
            query = query.Where(r => r.SubmittedAt < exclusiveEnd);
        }

        return query;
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

    public async Task<int> CountByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.ExpenseReports.CountAsync(r => r.UserId == userId, cancellationToken);
    }

    public async Task<int> CountPendingByCompanyIdAsync(
        Guid companyId, string? search = null, DateTime? startDate = null, DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        return await FilterPending(companyId, search, startDate, endDate).CountAsync(cancellationToken);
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
