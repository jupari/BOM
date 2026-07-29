using ExpenseManager.Domain.Entities;
using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Interfaces;

public interface IReportService
{
    Task<byte[]> GeneratePdfAsync(Guid? userId, Guid companyId, DateTime month, string? companyName = null, IEnumerable<ExpenseReportStatus>? statuses = null, CancellationToken cancellationToken = default);
    Task<byte[]> GenerateExcelAsync(Guid? userId, Guid companyId, DateTime month, string? companyName = null, IEnumerable<ExpenseReportStatus>? statuses = null, CancellationToken cancellationToken = default);

    /// <summary>Expense-level export (one row per expense) honoring whatever filters produced the list — used by GET /api/expenses/export.</summary>
    byte[] GenerateExpenseListExcel(IReadOnlyList<ExpenseListItemResponse> items);
}
