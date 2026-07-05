using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class PortfolioPaymentRepository : IPortfolioPaymentRepository
{
    private readonly ExpenseManagerDbContext _context;

    public PortfolioPaymentRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<List<PortfolioPayment>> GetByCompanyIdAsync(
        Guid companyId, Guid? agentId = null, Guid? customerId = null,
        DateTime? from = null, DateTime? to = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.PortfolioPayments
            .Include(p => p.Invoice)
            .Include(p => p.Customer)
            .Include(p => p.FieldAgent)
            .Where(p => p.CompanyId == companyId);

        if (agentId.HasValue) query = query.Where(p => p.FieldAgentId == agentId.Value);
        if (customerId.HasValue) query = query.Where(p => p.CustomerId == customerId.Value);
        if (from.HasValue) query = query.Where(p => p.PaidAt >= from.Value);
        if (to.HasValue) query = query.Where(p => p.PaidAt <= to.Value);

        return await query.OrderByDescending(p => p.PaidAt).ToListAsync(cancellationToken);
    }

    public void Add(PortfolioPayment payment) => _context.PortfolioPayments.Add(payment);
}
