using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(List<Customer> Items, int TotalCount)> GetByCompanyIdAsync(Guid companyId, int pageNumber, int pageSize, bool? isActive = null, string? zone = null, string? name = null, string? documentNumber = null, string? phone = null, string? agentName = null, string? type = null, CancellationToken cancellationToken = default);
    Task<List<Customer>> GetByAgentIdAsync(Guid agentId, CancellationToken cancellationToken = default);
    void Add(Customer customer);
    void Update(Customer customer);
    void Remove(Customer customer);
}
