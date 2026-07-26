using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface ICustomerTypeRepository
{
    Task<List<CustomerType>> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<CustomerType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CustomerType?> GetByNameAsync(Guid companyId, string name, CancellationToken cancellationToken = default);
    void Add(CustomerType customerType);
    void Update(CustomerType customerType);
}
