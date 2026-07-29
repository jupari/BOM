using ClosedXML.Excel;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ExpenseManager.Infrastructure.Services;

public class ReportService : IReportService
{
    // A company-wide export defaults to Submitted+Approved — drafts and rejected
    // reports would make the printed total meaningless.
    private static readonly ExpenseReportStatus[] DefaultExportStatuses =
        { ExpenseReportStatus.Submitted, ExpenseReportStatus.Approved };

    private readonly IUnitOfWork _unitOfWork;

    public ReportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<byte[]> GeneratePdfAsync(Guid? userId, Guid companyId, DateTime month, string? companyName = null, IEnumerable<ExpenseReportStatus>? statuses = null, CancellationToken cancellationToken = default)
    {
        var rows = await GetFilteredExpensesAsync(userId, companyId, month, statuses, cancellationToken);
        var categoryTotals = rows
            .GroupBy(r => r.Expense.Category)
            .OrderByDescending(g => g.Sum(r => r.Expense.Amount))
            .ToList();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Header().Column(col =>
                {
                    col.Item().Text("Detalle de Gastos").FontSize(16).Bold();
                    if (!string.IsNullOrEmpty(companyName))
                        col.Item().Text(companyName).FontSize(11).FontColor(Colors.Grey.Darken1);
                    col.Item().PaddingTop(4).Text($"Período: {month:MMMM yyyy}").FontSize(10);
                });

                page.Content().PaddingTop(10).Column(col =>
                {
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(65);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1.5f);
                            columns.ConstantColumn(75);
                            columns.ConstantColumn(45);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(3);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("Fecha").Bold();
                            header.Cell().Text("Empleado").Bold();
                            header.Cell().Text("Categoría").Bold();
                            header.Cell().Text("Monto").Bold();
                            header.Cell().Text("Moneda").Bold();
                            header.Cell().Text("Estado").Bold();
                            header.Cell().Text("Descripción").Bold();
                        });

                        foreach (var row in rows)
                        {
                            table.Cell().Text(row.Expense.ExpenseDate.ToString("dd/MM/yyyy"));
                            table.Cell().Text(row.EmployeeName);
                            table.Cell().Text(row.Expense.Category);
                            table.Cell().Text(row.Expense.Amount.ToString("N2"));
                            table.Cell().Text(row.Expense.Currency);
                            table.Cell().Text(StatusLabel(row.Status));
                            table.Cell().Text(row.Expense.Description);
                        }
                    });

                    col.Item().PaddingTop(8).AlignRight()
                        .Text($"Total: {rows.Sum(r => r.Expense.Amount):N2}").Bold();

                    col.Item().PaddingTop(24).Text("Resumen por Categoría").Bold().FontSize(12);
                    col.Item().PaddingTop(4).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("Categoría").Bold();
                            header.Cell().Text("Total").Bold();
                            header.Cell().Text("Cantidad").Bold();
                            header.Cell().Text("Promedio").Bold();
                        });

                        foreach (var cat in categoryTotals)
                        {
                            table.Cell().Text(cat.Key);
                            table.Cell().Text(cat.Sum(r => r.Expense.Amount).ToString("N2"));
                            table.Cell().Text(cat.Count().ToString());
                            table.Cell().Text(cat.Average(r => r.Expense.Amount).ToString("N2"));
                        }
                    });
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.CurrentPageNumber();
                    x.Span(" / ");
                    x.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }

    public async Task<byte[]> GenerateExcelAsync(Guid? userId, Guid companyId, DateTime month, string? companyName = null, IEnumerable<ExpenseReportStatus>? statuses = null, CancellationToken cancellationToken = default)
    {
        var rows = await GetFilteredExpensesAsync(userId, companyId, month, statuses, cancellationToken);

        using var workbook = new XLWorkbook();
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
        detailSheet.Cell(row, 2).Value = "Empleado";
        detailSheet.Cell(row, 3).Value = "Categoría";
        detailSheet.Cell(row, 4).Value = "Monto";
        detailSheet.Cell(row, 5).Value = "Moneda";
        detailSheet.Cell(row, 6).Value = "Estado";
        detailSheet.Cell(row, 7).Value = "Descripción";

        var headerRange = detailSheet.Range(row, 1, row, 7);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;

        row++;
        foreach (var r in rows)
        {
            detailSheet.Cell(row, 1).Value = r.Expense.ExpenseDate.ToString("dd/MM/yyyy");
            detailSheet.Cell(row, 2).Value = r.EmployeeName;
            detailSheet.Cell(row, 3).Value = r.Expense.Category;
            detailSheet.Cell(row, 4).Value = r.Expense.Amount;
            detailSheet.Cell(row, 5).Value = r.Expense.Currency;
            detailSheet.Cell(row, 6).Value = StatusLabel(r.Status);
            detailSheet.Cell(row, 7).Value = r.Expense.Description;
            row++;
        }

        detailSheet.Cell(row, 1).Value = "Total";
        detailSheet.Cell(row, 1).Style.Font.Bold = true;
        detailSheet.Cell(row, 4).Value = rows.Sum(r => r.Expense.Amount);
        detailSheet.Cell(row, 4).Style.Font.Bold = true;

        detailSheet.Columns(1, 7).AdjustToContents();

        var summarySheet = workbook.Worksheets.Add("Resumen");
        var categoryTotals = rows.GroupBy(r => r.Expense.Category)
            .OrderByDescending(g => g.Sum(r => r.Expense.Amount))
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
            summarySheet.Cell(row, 2).Value = cat.Sum(r => r.Expense.Amount);
            summarySheet.Cell(row, 3).Value = cat.Count();
            summarySheet.Cell(row, 4).Value = cat.Average(r => r.Expense.Amount);
            row++;
        }

        summarySheet.Cell(row, 1).Value = "Total General";
        summarySheet.Cell(row, 1).Style.Font.Bold = true;
        summarySheet.Cell(row, 2).Value = rows.Sum(r => r.Expense.Amount);
        summarySheet.Cell(row, 2).Style.Font.Bold = true;

        summarySheet.Columns(1, 4).AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private async Task<List<ReportExpenseRow>> GetFilteredExpensesAsync(
        Guid? userId, Guid companyId, DateTime month,
        IEnumerable<ExpenseReportStatus>? statuses, CancellationToken cancellationToken)
    {
        var startOfMonth = new DateTime(month.Year, month.Month, 1);
        var startOfNextMonth = startOfMonth.AddMonths(1);
        var allowedStatuses = (statuses ?? DefaultExportStatuses).ToHashSet();

        var reports = userId.HasValue
            ? await _unitOfWork.ExpenseReports.GetByUserIdAsync(userId.Value, 1, int.MaxValue, cancellationToken)
            : await _unitOfWork.ExpenseReports.GetAllByCompanyIdAsync(companyId, 1, int.MaxValue, cancellationToken);

        // Filtered by the expense's own date, not the report's PeriodMonth — the two
        // used to be ANDed together, which silently dropped expenses dated outside
        // their report's declared period.
        return reports
            .Where(r => allowedStatuses.Contains(r.Status))
            .SelectMany(r => r.Expenses.Select(e => new ReportExpenseRow(e, r.User?.Name ?? "(sin asignar)", r.Status)))
            .Where(row => row.Expense.ExpenseDate >= startOfMonth && row.Expense.ExpenseDate < startOfNextMonth)
            .OrderBy(row => row.Expense.ExpenseDate)
            .ToList();
    }

    public byte[] GenerateExpenseListExcel(IReadOnlyList<ExpenseListItemResponse> items)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Gastos");

        sheet.Cell(1, 1).Value = "Gastos";
        sheet.Cell(1, 1).Style.Font.Bold = true;
        sheet.Cell(1, 1).Style.Font.FontSize = 14;
        sheet.Cell(2, 1).Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";

        var row = 4;
        sheet.Cell(row, 1).Value = "Fecha";
        sheet.Cell(row, 2).Value = "Empleado";
        sheet.Cell(row, 3).Value = "Categoría";
        sheet.Cell(row, 4).Value = "Monto";
        sheet.Cell(row, 5).Value = "Moneda";
        sheet.Cell(row, 6).Value = "Estado";
        sheet.Cell(row, 7).Value = "Violación de Política";
        sheet.Cell(row, 8).Value = "Descripción";

        var headerRange = sheet.Range(row, 1, row, 8);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;

        row++;
        foreach (var item in items)
        {
            sheet.Cell(row, 1).Value = item.Date.ToString("dd/MM/yyyy");
            sheet.Cell(row, 2).Value = item.EmployeeName;
            sheet.Cell(row, 3).Value = item.Category;
            sheet.Cell(row, 4).Value = item.Amount;
            sheet.Cell(row, 5).Value = item.Currency;
            sheet.Cell(row, 6).Value = item.ReportStatus;
            sheet.Cell(row, 7).Value = item.PolicyViolation ? item.ViolationMessage ?? "Sí" : string.Empty;
            sheet.Cell(row, 8).Value = item.Description;
            row++;
        }

        sheet.Cell(row, 1).Value = "Total";
        sheet.Cell(row, 1).Style.Font.Bold = true;
        sheet.Cell(row, 4).Value = items.Sum(i => i.Amount);
        sheet.Cell(row, 4).Style.Font.Bold = true;

        sheet.Columns(1, 8).AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static string StatusLabel(ExpenseReportStatus status) => status switch
    {
        ExpenseReportStatus.Draft => "Borrador",
        ExpenseReportStatus.Submitted => "Enviado",
        ExpenseReportStatus.Approved => "Aprobado",
        ExpenseReportStatus.Rejected => "Rechazado",
        _ => status.ToString()
    };

    private sealed record ReportExpenseRow(Expense Expense, string EmployeeName, ExpenseReportStatus Status);
}
