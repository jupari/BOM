namespace ExpenseManager.Application.Interfaces;

public record ExpenseAnomaly(
    Guid ExpenseId,
    Guid UserId,
    string UserName,
    string Category,
    decimal Amount,
    decimal CategoryAverage,
    double ZScore,
    string Reason,
    DateTime OccurredAt);

public record PortfolioRiskItem(
    Guid CustomerId,
    string CustomerName,
    decimal TotalBalance,
    decimal OverdueBalance,
    int OverdueDays,
    string RiskLevel);

public interface IAnomalyDetectionService
{
    Task<List<ExpenseAnomaly>> DetectExpenseAnomaliesAsync(Guid companyId, DateTime from, DateTime to, CancellationToken cancellationToken = default);
    Task<List<PortfolioRiskItem>> AssessPortfolioRiskAsync(Guid companyId, CancellationToken cancellationToken = default);
}
