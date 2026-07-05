using Microsoft.EntityFrameworkCore;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Infrastructure.Persistence;

namespace ExpenseManager.Infrastructure.Services;

public class AnomalyDetectionService : IAnomalyDetectionService
{
    private readonly ExpenseManagerDbContext _context;

    public AnomalyDetectionService(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<List<ExpenseAnomaly>> DetectExpenseAnomaliesAsync(
        Guid companyId, DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        var expenses = await _context.Expenses
            .Include(e => e.Report)
                .ThenInclude(r => r.User)
            .Where(e => e.Report.User.CompanyId == companyId
                && e.ExpenseDate >= from && e.ExpenseDate <= to)
            .Select(e => new
            {
                e.Id,
                UserId = e.Report.UserId,
                UserName = e.Report.User.Name,
                e.Category,
                e.Amount,
                Date = e.ExpenseDate
            })
            .ToListAsync(cancellationToken);

        var anomalies = new List<ExpenseAnomaly>();

        var byCategory = expenses.GroupBy(e => e.Category);
        foreach (var group in byCategory)
        {
            var amounts = group.Select(e => (double)e.Amount).ToList();
            if (amounts.Count < 3) continue;

            var mean = amounts.Average();
            var stdDev = Math.Sqrt(amounts.Sum(a => Math.Pow(a - mean, 2)) / amounts.Count);
            if (stdDev == 0) continue;

            foreach (var expense in group)
            {
                var zScore = ((double)expense.Amount - mean) / stdDev;
                if (Math.Abs(zScore) >= 2.0)
                {
                    anomalies.Add(new ExpenseAnomaly(
                        ExpenseId: expense.Id,
                        UserId: expense.UserId,
                        UserName: expense.UserName,
                        Category: expense.Category,
                        Amount: expense.Amount,
                        CategoryAverage: (decimal)mean,
                        ZScore: Math.Round(zScore, 2),
                        Reason: zScore > 0
                            ? $"Monto {Math.Round(zScore, 1)}σ sobre el promedio de {expense.Category}"
                            : $"Monto {Math.Abs(Math.Round(zScore, 1))}σ bajo el promedio de {expense.Category}",
                        OccurredAt: expense.Date));
                }
            }
        }

        return anomalies.OrderByDescending(a => Math.Abs(a.ZScore)).ToList();
    }

    public async Task<List<PortfolioRiskItem>> AssessPortfolioRiskAsync(
        Guid companyId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var invoices = await _context.Invoices
            .Include(i => i.Customer)
            .Where(i => i.CompanyId == companyId && i.Balance > 0)
            .ToListAsync(cancellationToken);

        return invoices
            .GroupBy(i => i.CustomerId)
            .Select(g =>
            {
                var totalBalance = g.Sum(i => i.Balance);
                var overdueInvoices = g.Where(i => i.DueAt < now).ToList();
                var overdueBalance = overdueInvoices.Sum(i => i.Balance);
                var maxOverdueDays = overdueInvoices.Any()
                    ? (int)(now - overdueInvoices.Min(i => i.DueAt)).TotalDays
                    : 0;

                var riskLevel = (overdueBalance, maxOverdueDays) switch
                {
                    _ when maxOverdueDays > 90 => "Critical",
                    _ when maxOverdueDays > 30 => "High",
                    _ when overdueBalance > 0 => "Medium",
                    _ => "Low"
                };

                return new PortfolioRiskItem(
                    CustomerId: g.Key,
                    CustomerName: g.First().Customer?.Name ?? string.Empty,
                    TotalBalance: totalBalance,
                    OverdueBalance: overdueBalance,
                    OverdueDays: maxOverdueDays,
                    RiskLevel: riskLevel);
            })
            .OrderByDescending(r => r.OverdueDays)
            .ToList();
    }
}
