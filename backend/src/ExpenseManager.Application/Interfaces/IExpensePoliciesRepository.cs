using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IExpensePoliciesRepository
{
    Task<List<ExpensePolicy>> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<ExpensePolicy?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    void Add(ExpensePolicy policy);
    void Update(ExpensePolicy policy);
    void Delete(ExpensePolicy policy);
}
