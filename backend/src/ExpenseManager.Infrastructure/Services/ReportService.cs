using ClosedXML.Excel;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<byte[]> GeneratePdfAsync(Guid? userId, Guid companyId, DateTime month, string? companyName = null, CancellationToken cancellationToken = default)
    {
        return await GenerateExcelAsync(userId, companyId, month, companyName, cancellationToken);
    }

    public async Task<byte[]> GenerateExcelAsync(Guid? userId, Guid companyId, DateTime month, string? companyName = null, CancellationToken cancellationToken = default)
    {
        var expenses = await GetFilteredExpensesAsync(userId, companyId, month, cancellationToken);

        using (var workbook = new XLWorkbook())
        {
            var detailSheet = workbook.Worksheets.Add("Detalle de Gastos");

            detailSheet.Cell(1, 1).Value = "Detalle de Gastos";
            detailSheet.Cell(1, 1).Style.Font.Bold = true;
            detailSheet.Cell(1, 1).Style.Font.FontSize = 14;

            if (!string.IsNullOrEmpty(companyName))
            {
                detailSheet.Cell(2, 1).Value = companyName;
            }

            detailSheet.Cell(3, 1).Value = "Período";
            detailSheet.Cell(3, 2).Value = month.ToString("MMMM yyyy");

            var row = 5;
            detailSheet.Cell(row, 1).Value = "Fecha";
            detailSheet.Cell(row, 2).Value = "Categoría";
            detailSheet.Cell(row, 3).Value = "Monto";
            detailSheet.Cell(row, 4).Value = "Moneda";
            detailSheet.Cell(row, 5).Value = "Descripción";

            var headerRange = detailSheet.Range(row, 1, row, 5);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;

            row++;
            foreach (var expense in expenses)
            {
                detailSheet.Cell(row, 1).Value = expense.ExpenseDate.ToString("dd/MM/yyyy");
                detailSheet.Cell(row, 2).Value = expense.Category;
                detailSheet.Cell(row, 3).Value = expense.Amount;
                detailSheet.Cell(row, 4).Value = expense.Currency;
                detailSheet.Cell(row, 5).Value = expense.Description;
                row++;
            }

            detailSheet.Cell(row, 1).Value = "Total";
            detailSheet.Cell(row, 1).Style.Font.Bold = true;
            detailSheet.Cell(row, 3).Value = expenses.Sum(e => e.Amount);
            detailSheet.Cell(row, 3).Style.Font.Bold = true;

            detailSheet.Columns(1, 5).AdjustToContents();

            var summarySheet = workbook.Worksheets.Add("Resumen");
            var categoryTotals = expenses.GroupBy(e => e.Category)
                .OrderByDescending(g => g.Sum(e => e.Amount))
                .ToList();

            summarySheet.Cell(1, 1).Value = "Resumen por Categoría";
            summarySheet.Cell(1, 1).Style.Font.Bold = true;
            summarySheet.Cell(1, 1).Style.Font.FontSize = 14;

            row = 3;
            summarySheet.Cell(row, 1).Value = "Categoría";
            summarySheet.Cell(row, 2).Value = "Total";
            summarySheet.Cell(row, 3).Value = "Cantidad";
            summarySheet.Cell(row, 4).Value = "Promedio";

            headerRange = summarySheet.Range(row, 1, row, 4);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGreen;

            row++;
            foreach (var cat in categoryTotals)
            {
                summarySheet.Cell(row, 1).Value = cat.Key;
                summarySheet.Cell(row, 2).Value = cat.Sum(e => e.Amount);
                summarySheet.Cell(row, 3).Value = cat.Count();
                summarySheet.Cell(row, 4).Value = cat.Average(e => e.Amount);
                row++;
            }

            summarySheet.Cell(row, 1).Value = "Total General";
            summarySheet.Cell(row, 1).Style.Font.Bold = true;
            summarySheet.Cell(row, 2).Value = expenses.Sum(e => e.Amount);
            summarySheet.Cell(row, 2).Style.Font.Bold = true;

            summarySheet.Columns(1, 4).AdjustToContents();

            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                return stream.ToArray();
            }
        }
    }

    private async Task<List<Expense>> GetFilteredExpensesAsync(Guid? userId, Guid companyId, DateTime month, CancellationToken cancellationToken)
    {
        var startOfMonth = new DateTime(month.Year, month.Month, 1);
        var startOfNextMonth = startOfMonth.AddMonths(1);

        var reports = userId.HasValue
            ? await _unitOfWork.ExpenseReports.GetByUserIdAsync(userId.Value, 1, int.MaxValue, cancellationToken)
            : await _unitOfWork.ExpenseReports.GetAllByCompanyIdAsync(companyId, 1, int.MaxValue, cancellationToken);

        return reports
            .Where(r => r.PeriodMonth >= startOfMonth && r.PeriodMonth < startOfNextMonth)
            .SelectMany(r => r.Expenses)
            .Where(e => e.ExpenseDate >= startOfMonth && e.ExpenseDate < startOfNextMonth)
            .OrderBy(e => e.ExpenseDate)
            .ToList();
    }
}
