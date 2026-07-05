using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(List<Order> Items, int TotalCount)> GetByCompanyIdAsync(Guid companyId, int pageNumber, int pageSize, Guid? agentId = null, Guid? customerId = null, Guid? visitId = null, OrderStatus? status = null, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default);
    void Add(Order order);
    void Update(Order order);
}
