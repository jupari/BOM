namespace ExpenseManager.Application.Interfaces;

public record RouteStop(
    Guid CustomerId,
    string CustomerName,
    string Address,
    decimal Latitude,
    decimal Longitude,
    int Priority,
    string PriorityReason,
    decimal? OverdueBalance);

public record OptimizedRoute(
    Guid AgentId,
    string AgentName,
    DateTime Date,
    List<RouteStop> Stops,
    int EstimatedMinutes);

public interface IRouteOptimizationService
{
    Task<OptimizedRoute> OptimizeRouteAsync(Guid agentId, Guid companyId, DateTime date, CancellationToken cancellationToken = default);
}
