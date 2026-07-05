using Microsoft.EntityFrameworkCore;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Common;
using ExpenseManager.Infrastructure.Persistence;

namespace ExpenseManager.Infrastructure.Services;

public class RouteOptimizationService : IRouteOptimizationService
{
    private readonly ExpenseManagerDbContext _context;

    public RouteOptimizationService(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<OptimizedRoute> OptimizeRouteAsync(
        Guid agentId, Guid companyId, DateTime date, CancellationToken cancellationToken = default)
    {
        var agent = await _context.Users.FindAsync([agentId], cancellationToken)
            ?? throw new InvalidOperationException("Agent not found");

        // Customers assigned to this agent with geo coordinates
        var customers = await _context.Customers
            .Where(c => c.CompanyId == companyId
                && c.AssignedAgentId == agentId
                && c.IsActive
                && c.Latitude != null && c.Longitude != null)
            .ToListAsync(cancellationToken);

        if (!customers.Any())
            return new OptimizedRoute(agentId, agent.Name, date, new List<RouteStop>(), 0);

        var now = DateTime.UtcNow;

        // Load overdue invoices for priority scoring
        var customerIds = customers.Select(c => c.Id).ToHashSet();
        var overdueByCustomer = await _context.Invoices
            .Where(i => i.CompanyId == companyId
                && customerIds.Contains(i.CustomerId)
                && i.Balance > 0 && i.DueAt < now)
            .GroupBy(i => i.CustomerId)
            .Select(g => new { CustomerId = g.Key, Balance = g.Sum(i => i.Balance) })
            .ToDictionaryAsync(x => x.CustomerId, x => x.Balance, cancellationToken);

        // Build stops with priority
        var stops = customers.Select(c =>
        {
            var overdue = overdueByCustomer.GetValueOrDefault(c.Id, 0);
            var priority = overdue > 1_000_000 ? 1
                : overdue > 100_000 ? 2
                : overdue > 0 ? 3
                : 4;
            var reason = overdue > 0
                ? $"Cartera vencida: ${overdue:N0}"
                : "Visita de rutina";

            return new RouteStop(
                CustomerId: c.Id,
                CustomerName: c.Name,
                Address: c.Address ?? string.Empty,
                Latitude: c.Latitude!.Value,
                Longitude: c.Longitude!.Value,
                Priority: priority,
                PriorityReason: reason,
                OverdueBalance: overdue > 0 ? overdue : null);
        }).ToList();

        // Nearest-neighbor heuristic starting from first stop (sorted by priority)
        var ordered = NearestNeighbor(stops.OrderBy(s => s.Priority).ToList());
        var estimatedMinutes = ordered.Count * 30 + (ordered.Count - 1) * 15;

        return new OptimizedRoute(agentId, agent.Name, date, ordered, estimatedMinutes);
    }

    private static List<RouteStop> NearestNeighbor(List<RouteStop> stops)
    {
        if (stops.Count <= 1) return stops;

        var result = new List<RouteStop>();
        var remaining = stops.ToList();
        var current = remaining[0];
        result.Add(current);
        remaining.Remove(current);

        while (remaining.Count > 0)
        {
            var next = remaining
                .OrderBy(s => GeoUtils.HaversineDistanceMeters(current.Latitude, current.Longitude, s.Latitude, s.Longitude))
                .First();
            result.Add(next);
            remaining.Remove(next);
            current = next;
        }
        return result;
    }
}
