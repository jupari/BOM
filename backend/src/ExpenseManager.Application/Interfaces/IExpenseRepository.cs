using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IExpenseRepository
{
    Task<Expense?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Expense>> GetByReportIdAsync(Guid reportId, CancellationToken cancellationToken = default);
    void Add(Expense expense);
    void Update(Expense expense);
    void Delete(Expense expense);
}
