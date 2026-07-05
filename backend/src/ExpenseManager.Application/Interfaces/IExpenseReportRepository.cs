using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IExpenseReportRepository
{
    Task<ExpenseReport?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<ExpenseReport>> GetByUserIdAsync(Guid userId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<List<ExpenseReport>> GetPendingByCompanyIdAsync(Guid companyId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<List<ExpenseReport>> GetAllByCompanyIdAsync(Guid companyId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    void Add(ExpenseReport report);
    void Update(ExpenseReport report);
}
