namespace ExpenseManager.Application.Interfaces;

public interface IReportService
{
    Task<byte[]> GeneratePdfAsync(Guid? userId, Guid companyId, DateTime month, string? companyName = null, CancellationToken cancellationToken = default);
    Task<byte[]> GenerateExcelAsync(Guid? userId, Guid companyId, DateTime month, string? companyName = null, CancellationToken cancellationToken = default);
}
