using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IPortfolioPaymentRepository
{
    Task<List<PortfolioPayment>> GetByCompanyIdAsync(Guid companyId, Guid? agentId = null, Guid? customerId = null, DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default);
    void Add(PortfolioPayment payment);
}
