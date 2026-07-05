using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly ExpenseManagerDbContext _context;

    public InvoiceRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<Invoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Invoices
            .Include(i => i.Customer)
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<(List<Invoice> Items, int TotalCount, decimal TotalBalance)> GetByCompanyIdAsync(
        Guid companyId, int pageNumber, int pageSize,
        Guid? customerId = null, InvoiceStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Invoices
            .Include(i => i.Customer)
            .Where(i => i.CompanyId == companyId);

        if (customerId.HasValue) query = query.Where(i => i.CustomerId == customerId.Value);
        if (status.HasValue) query = query.Where(i => i.Status == status.Value);

        var totalCount = await query.CountAsync(cancellationToken);
        var totalBalance = await query.SumAsync(i => i.Balance, cancellationToken);
        var items = await query
            .OrderByDescending(i => i.DueAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount, totalBalance);
    }

    public async Task<List<Invoice>> GetPendingByCustomerAsync(Guid customerId, Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _context.Invoices
            .Include(i => i.Customer)
            .Where(i => i.CustomerId == customerId && i.CompanyId == companyId
                && i.Status != InvoiceStatus.Paid && i.Status != InvoiceStatus.Paid)
            .OrderBy(i => i.DueAt)
            .ToListAsync(cancellationToken);
    }

    public void Add(Invoice invoice) => _context.Invoices.Add(invoice);
    public void Update(Invoice invoice) => _context.Invoices.Update(invoice);
}
