using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ExpenseManagerDbContext _context;

    public OrderRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.FieldAgent)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<(List<Order> Items, int TotalCount)> GetByCompanyIdAsync(
        Guid companyId, int pageNumber, int pageSize,
        Guid? agentId = null, Guid? customerId = null, Guid? visitId = null,
        OrderStatus? status = null, DateTime? fromDate = null, DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.FieldAgent)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Where(o => o.CompanyId == companyId);

        if (agentId.HasValue) query = query.Where(o => o.FieldAgentId == agentId.Value);
        if (customerId.HasValue) query = query.Where(o => o.CustomerId == customerId.Value);
        if (visitId.HasValue) query = query.Where(o => o.VisitId == visitId.Value);
        if (status.HasValue) query = query.Where(o => o.Status == status.Value);
        if (fromDate.HasValue) query = query.Where(o => o.CreatedAt >= fromDate.Value.Date);
        if (toDate.HasValue) query = query.Where(o => o.CreatedAt < toDate.Value.Date.AddDays(1));

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public void Add(Order order) => _context.Orders.Add(order);
    public void Update(Order order) => _context.Orders.Update(order);
}
