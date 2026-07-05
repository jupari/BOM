using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly ExpenseManagerDbContext _context;

    public ExpenseRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<Expense?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Expenses.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
    }

    public async Task<List<Expense>> GetByReportIdAsync(Guid reportId, CancellationToken cancellationToken = default)
    {
        return await _context.Expenses
            .Where(e => e.ReportId == reportId)
            .OrderByDescending(e => e.ExpenseDate)
            .ToListAsync(cancellationToken);
    }

    public void Add(Expense expense)
    {
        _context.Expenses.Add(expense);
    }

    public void Update(Expense expense)
    {
        _context.Expenses.Update(expense);
    }

    public void Delete(Expense expense)
    {
        _context.Expenses.Remove(expense);
    }
}
