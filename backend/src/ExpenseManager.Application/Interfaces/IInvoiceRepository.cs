using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IInvoiceRepository
{
    Task<Invoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(List<Invoice> Items, int TotalCount, decimal TotalBalance)> GetByCompanyIdAsync(Guid companyId, int pageNumber, int pageSize, Guid? customerId = null, InvoiceStatus? status = null, CancellationToken cancellationToken = default);
    Task<List<Invoice>> GetPendingByCustomerAsync(Guid customerId, Guid companyId, CancellationToken cancellationToken = default);
    void Add(Invoice invoice);
    void Update(Invoice invoice);
}
