using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IExpenseCategoriesRepository
{
    Task<List<ExpenseCategory>> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<ExpenseCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ExpenseCategory?> GetByNameAsync(Guid companyId, string name, CancellationToken cancellationToken = default);
    void Add(ExpenseCategory category);
    void Update(ExpenseCategory category);
    void Delete(ExpenseCategory category);
}
